using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Filters;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Pageds;
using SistemaDeCadastro.Domain.SistemaCadastroContext;
using SistemaDeCadastro.Infra.Interface;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace SistemaDeCadastro.Infra.Repository
{
    public class MedicationAdministrationRepository : BaseRepository<MedicationAdministration>, IMedicationAdministrationRepository
    {
        private readonly SistemaDeCadastroContext _context;
        public MedicationAdministrationRepository(SistemaDeCadastroContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<List<MedicationAdministration>> GetById(long ind)
        {
            return await this.FindBy(c => c.Id == ind);
        }

        public async Task<int> DeleteAllGlobal()
        {
            return await _context.MedicationAdministrations
                .IgnoreQueryFilters()
                .ExecuteDeleteAsync();
        }
        public async Task<List<MedicationAdministration>> GetMedicationAdministrationByStatus(string status)
        {
            return await this.FindBy(c => c.Status == status);
        }

        public async Task<PagedMedicationAdministrationDTO> GetMedicationAdministrationByFilter(MedicationAdministrationFilterDTO filter)
        {
            var page = filter.Page <= 0 ? 1 : filter.Page; 
            var medicineId = filter.MedicineId;

            var query = from m in _context.MedicationAdministrations
                        join p in _context.Patients on m.PatientId equals p.Id
                        join e in _context.Employees on m.EmployeeId equals (long?)e.Id into eGroup
                        from e in eGroup.DefaultIfEmpty()
                        join mpcc in _context.MedicinePatientClinicalConditions
                            on m.MedicinePatientClinicalConditionId equals mpcc.Id into mpccGroup
                        from mpcc in mpccGroup.DefaultIfEmpty()
                        join med in _context.Medicines
                            on mpcc.MedicineId equals med.Id into medGroup
                        from med in medGroup.DefaultIfEmpty()
                        where medicineId == null || (mpcc != null && mpcc.MedicineId == medicineId)
                        select new MedicationAdministrationDTO
                        {
                            Id = m.Id,
                            MedicinePatientClinicalConditionId = m.MedicinePatientClinicalConditionId,
                            PatientId = m.PatientId,
                            NamePatient = p.Name,
                            MedicineName = med != null ? med.Name : null,
                            PrescribedDosage = mpcc != null ? mpcc.PrescribedDosage : null,
                            EmployeeId = m.EmployeeId,
                            EmployeeName = e != null ? e.Name : null,
                            ScheduledDateTime = m.ScheduledDateTime,
                            AdministeredDateTime = m.AdministeredDateTime,
                            Status = m.Status,
                            Observations = m.Observations,
                            CreatedAt = m.CreatedAt,
                            AdministrationTime = mpcc != null ? mpcc.AdministrationTime : null
                        };
            if(filter.Id.HasValue)
            {
                query = query.Where(c => c.Id == filter.Id.Value);
            }
            if(!string.IsNullOrEmpty(filter.Status))
            {
                query = query.Where(c => c.Status == filter.Status);
            }
            if(filter.PatientId.HasValue)
            {
                query = query.Where(c => c.PatientId == filter.PatientId.Value);
            }
            if(filter.EmployeeId.HasValue) {
                query = query.Where(c => c.EmployeeId == filter.EmployeeId.Value);
            }
            if (filter.ScheduledDateTime.HasValue)
            {
                var startTime = filter.ScheduledDateTime.Value;
                var endTime = startTime.Add(TimeSpan.FromMinutes(1));

                query = query.Where(a => a.ScheduledDateTime >= startTime && a.ScheduledDateTime < endTime);
            }
            if (filter.AdministeredDateTime.HasValue)
            {
                var startTime = filter.AdministeredDateTime.Value;
                var endTime = startTime.Add(TimeSpan.FromMinutes(1));
                query = query.Where(a => a.AdministeredDateTime >= startTime && a.AdministeredDateTime < endTime);
            }
            if (!string.IsNullOrEmpty(filter.Observations))
            {
                query = query.Where(c => c.Observations == filter.Observations);    
            }
            var ret = new PagedMedicationAdministrationDTO();

            ret.Page = page;

            ret.Count = await query.CountAsync();

            ret.TotalPages = ret.Count % ret.ItensPerPage > 0
                ? (ret.Count / ret.ItensPerPage) + 1
                : ret.Count / ret.ItensPerPage;

            ret.MedicationAdministration = await query
                .OrderByDescending(c => c.Id)
                .Skip((page - 1) * ret.ItensPerPage)
                .Take(ret.ItensPerPage)
                .ToListAsync();

            var today = SistemaDeCadastro.Domain.Utils.DateTimeUtils.NowSaoPaulo().Date;
            foreach (var dto in ret.MedicationAdministration)
            {
                if (dto.AdministrationTime.HasValue)
                {
                    dto.NextDoseDateTime = SistemaDeCadastro.Domain.Utils.DateTimeUtils
                        .ToSaoPauloOffset(today.Add(dto.AdministrationTime.Value));

                    if (dto.ScheduledDateTime.TimeOfDay == TimeSpan.Zero)
                    {
                        dto.ScheduledDateTime = dto.ScheduledDateTime.Date.Add(dto.AdministrationTime.Value);
                    }
                }
            }

            return ret;
        }

        public async Task<List<MedicineReminderDTO>> GetMedicineReminders()
        {
            var now = SistemaDeCadastro.Domain.Utils.DateTimeUtils.NowSaoPaulo();
            var today = now.Date;
            var tomorrow = today.AddDays(1);

            var administrationsToday = await _context.MedicationAdministrations
                .AsNoTracking()
                .Where(x =>
                    (x.ScheduledDateTime >= today && x.ScheduledDateTime < tomorrow) ||
                    (x.AdministeredDateTime != null &&
                     x.AdministeredDateTime >= today && x.AdministeredDateTime < tomorrow)
                )
                .Select(x => new { x.MedicinePatientClinicalConditionId, x.PatientId })
                .ToListAsync();

            var query =
                from mpcc in _context.MedicinePatientClinicalConditions.AsNoTracking()

                join medicine in _context.Medicines.AsNoTracking()
                    on mpcc.MedicineId equals medicine.Id

                join pcc in _context.PatientClinicalConditions.AsNoTracking()
                    on mpcc.PatientClinicalConditionId equals pcc.Id

                join patient in _context.Patients.AsNoTracking()
                    on pcc.PatientId equals patient.Id

                join employee in _context.Employees.AsNoTracking()
                    on mpcc.ResponsibleEmployeeId equals (long?)employee.Id into employeeGroup
                from employee in employeeGroup.DefaultIfEmpty()

                where mpcc.AdministrationTime != null
                      && (mpcc.StartDate == null || mpcc.StartDate < tomorrow)
                      && (mpcc.EndDate == null || mpcc.EndDate >= today)

                select new
                {
                    MedicinePatientClinicalConditionId = mpcc.Id,
                    PatientId = patient.Id,
                    PatientName = patient.Name,
                    MedicineName = medicine.Name,
                    Dosage = mpcc.PrescribedDosage,
                    Frequency = mpcc.Frequency,
                    AdministrationTime = mpcc.AdministrationTime,
                    StartDate = mpcc.StartDate,
                    EndDate = mpcc.EndDate,
                    ResponsibleEmployeeName = employee != null ? employee.Name : "Não informado"
                };

            var items = await query.ToListAsync();

                        var result = items
                            .Select(item =>
                            {
                                var nextDoseDateTime = today.Add(item.AdministrationTime.Value);

                                var alreadyAdministered = administrationsToday.Any(a =>
                                     a.MedicinePatientClinicalConditionId == item.MedicinePatientClinicalConditionId &&
                                     a.PatientId == item.PatientId);

                                if (alreadyAdministered)
                        return null;

                    var totalMinutes = (nextDoseDateTime - now).TotalMinutes;
                    var minutesRemaining = totalMinutes >= 0
                        ? (int)Math.Ceiling(totalMinutes)
                        : -(int)Math.Ceiling(-totalMinutes);

                    var alertText = BuildAlertText(minutesRemaining);

                    return new MedicineReminderDTO
                    {
                        MedicinePatientClinicalConditionId = item.MedicinePatientClinicalConditionId,
                        PatientId = item.PatientId,
                        PatientName = item.PatientName,
                        MedicineName = item.MedicineName,
                        Dosage = item.Dosage,
                        Frequency = item.Frequency,
                        AdministrationTime = item.AdministrationTime,
                        NextDoseDateTime = SistemaDeCadastro.Domain.Utils.DateTimeUtils.ToSaoPauloOffset(nextDoseDateTime),
                        MinutesRemaining = minutesRemaining,
                        AlertText = alertText,
                        ResponsibleEmployeeName = item.ResponsibleEmployeeName
                    };
                })
                .Where(x => x != null)
                .OrderBy(x => x.MinutesRemaining)
                .ToList();

            return result;
        }

        private static string BuildAlertText(int minutesRemaining)
        {
            if (minutesRemaining == 0)
                return "Administrar agora";

            var atrasado = minutesRemaining < 0;
            var total = Math.Abs(minutesRemaining);
            var horas = total / 60;
            var minutos = total % 60;

            string tempo;
            if (horas > 0 && minutos > 0)
                tempo = $"{horas}h {minutos:D2}min";
            else if (horas > 0)
                tempo = $"{horas}h";
            else
                tempo = $"{minutos} min";

            return atrasado ? $"Atrasado há {tempo}" : $"Em {tempo}";
        }

        public async Task<List<DailyMedicationReportItemDTO>> GetDailyMedicationReport(DateTime? referenceDate, long? patientId)
        {
            var now = SistemaDeCadastro.Domain.Utils.DateTimeUtils.NowSaoPaulo();
            var day = (referenceDate ?? now).Date;
            var nextDay = day.AddDays(1);

            var administrationsOnDay = await _context.MedicationAdministrations
                .AsNoTracking()
                .Where(x =>
                    (x.ScheduledDateTime >= day && x.ScheduledDateTime < nextDay) ||
                    (x.AdministeredDateTime != null &&
                     x.AdministeredDateTime >= day && x.AdministeredDateTime < nextDay))
                .ToListAsync();

            var query =
                from mpcc in _context.MedicinePatientClinicalConditions.AsNoTracking()
                join medicine in _context.Medicines.AsNoTracking()
                    on mpcc.MedicineId equals medicine.Id
                join pcc in _context.PatientClinicalConditions.AsNoTracking()
                    on mpcc.PatientClinicalConditionId equals pcc.Id
                join patient in _context.Patients.AsNoTracking()
                    on pcc.PatientId equals patient.Id
                join employee in _context.Employees.AsNoTracking()
                    on mpcc.ResponsibleEmployeeId equals (long?)employee.Id into employeeGroup
                from employee in employeeGroup.DefaultIfEmpty()
                where mpcc.AdministrationTime != null
                      && (mpcc.StartDate == null || mpcc.StartDate < nextDay)
                      && (mpcc.EndDate == null || mpcc.EndDate >= day)
                      && (patientId == null || patient.Id == patientId.Value)
                select new
                {
                    MedicinePatientClinicalConditionId = mpcc.Id,
                    PatientId = patient.Id,
                    PatientName = patient.Name,
                    MedicineName = medicine.Name,
                    Dosage = mpcc.PrescribedDosage,
                    Frequency = mpcc.Frequency,
                    AdministrationTime = mpcc.AdministrationTime,
                    ResponsibleEmployeeName = employee != null ? employee.Name : "Não informado"
                };

            var items = await query.ToListAsync();

            var result = items
                .Select(item =>
                {
                    var scheduled = day.Add(item.AdministrationTime.Value);

                    var records = administrationsOnDay
                        .Where(a =>
                            a.MedicinePatientClinicalConditionId == item.MedicinePatientClinicalConditionId &&
                            a.PatientId == item.PatientId)
                        .ToList();

                    var administration = records.FirstOrDefault(a =>
                        SistemaDeCadastro.Domain.Utils.MedicationStatus.WasGiven(a.Status, a.AdministeredDateTime));

                    var notGiven = administration == null
                        ? records.FirstOrDefault(a =>
                            SistemaDeCadastro.Domain.Utils.MedicationStatus.IsNotAdministered(a.Status))
                        : null;

                    string status;
                    DateTimeOffset? administeredAt = null;
                    string observations = string.Empty;

                    if (administration != null)
                    {
                        status = "Administrado";
                        observations = administration.Observations ?? string.Empty;
                        if (administration.AdministeredDateTime != null)
                            administeredAt = SistemaDeCadastro.Domain.Utils.DateTimeUtils
                                .ToSaoPauloOffset(administration.AdministeredDateTime.Value);
                    }
                    else if (notGiven != null)
                    {
                        status = notGiven.Status!.Trim().StartsWith("Cancel", StringComparison.OrdinalIgnoreCase)
                            ? "Cancelado"
                            : "Não administrado";
                        observations = notGiven.Observations ?? string.Empty;
                    }
                    else
                    {
                        status = scheduled < now ? "Atrasado" : "Pendente";
                    }

                    return new DailyMedicationReportItemDTO
                    {
                        MedicinePatientClinicalConditionId = item.MedicinePatientClinicalConditionId,
                        PatientId = item.PatientId,
                        PatientName = item.PatientName,
                        MedicineName = item.MedicineName,
                        Dosage = item.Dosage,
                        Frequency = item.Frequency,
                        ResponsibleEmployeeName = item.ResponsibleEmployeeName,
                        AdministrationTime = item.AdministrationTime,
                        ScheduledDateTime = SistemaDeCadastro.Domain.Utils.DateTimeUtils.ToSaoPauloOffset(scheduled),
                        AdministeredDateTime = administeredAt,
                        Status = status,
                        Observations = observations
                    };
                })
                .OrderBy(x => x.PatientName)
                .ThenBy(x => x.ScheduledDateTime)
                .ToList();

            return result;
        }
    }
}
