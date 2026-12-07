using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Filters;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Pageds;
using SistemaDeCadastro.Domain.Utils;
using SistemaDeCadastro.Infra.Interface;
using SistemaDeCadastro.Infra.Repository;

namespace SistemaDeCadastro.APP.APP
{
    public class MedicationAdministrationApp : IMedicationAdministrationApp
    {
        private readonly IMedicationAdministrationRepository _medicationAdministrationRepository;
        private readonly IMedicinePatientClinicalConditionRepository _medicinePatientClinicalConditionRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly IEmployeeRepository _employeeRepository;
        public MedicationAdministrationApp(
            IMedicationAdministrationRepository medicationAdministrationRepository,
            IMedicinePatientClinicalConditionRepository medicinePatientClinicalConditionRepository,
            IPatientRepository patientRepository,
            IEmployeeRepository employeeRepository)
        {
            this._medicationAdministrationRepository = medicationAdministrationRepository;
            this._medicinePatientClinicalConditionRepository = medicinePatientClinicalConditionRepository;
            this._patientRepository = patientRepository;
            this._employeeRepository = employeeRepository;
        }

        private const string InactiveEmployeeMessage = "Funcionário inativo não pode registrar novas administrações de medicamento.";

        private async Task<bool> EmployeeIsInactive(long? employeeId) =>
            employeeId.HasValue && await _employeeRepository.Any(e => e.Id == employeeId.Value && !e.Active);

        private async Task<string?> ValidateReferences(long medicinePatientClinicalConditionId, long patientId, long? employeeId)
        {
            if (!await _patientRepository.Any(p => p.Id == patientId))
                return "Acolhido não encontrado para a instituição do usuário logado.";

            if (!await _medicinePatientClinicalConditionRepository.Any(m =>
                    m.Id == medicinePatientClinicalConditionId &&
                    m.PatientClinicalCondition.PatientId == patientId))
                return "Medicamento programado não encontrado para este acolhido.";

            if (employeeId.HasValue && !await _employeeRepository.Any(e => e.Id == employeeId.Value))
                return "Funcionário não encontrado para a instituição do usuário logado.";

            return null;
        }

        public async Task<List<MedicationAdministration>> GetById(long ind) =>
            await this._medicationAdministrationRepository.GetById(ind);
        public async Task<PagedMedicationAdministrationDTO> GetMedicationAdministrationByFilter(MedicationAdministrationFilterDTO filter) =>
            await this._medicationAdministrationRepository.GetMedicationAdministrationByFilter(filter); 
        public async Task<List<MedicationAdministration>> GetMedicationAdministrationByStatus(string status) =>
            await this._medicationAdministrationRepository.GetMedicationAdministrationByStatus(status);
        public async Task<List<MedicineReminderDTO>> GetMedicineReminders() =>
    await _medicationAdministrationRepository.GetMedicineReminders();
        public async Task<List<DailyMedicationReportItemDTO>> GetDailyMedicationReport(DateTime? referenceDate, long? patientId) =>
            await _medicationAdministrationRepository.GetDailyMedicationReport(referenceDate, patientId);
        public async Task<ApiResponse> Create(
     CreateMedicationAdministrationDTO medicationAdministration)
        {
            ApiResponse ret = new();

            try
            {
                var referenceError = await ValidateReferences(
                    medicationAdministration.MedicinePatientClinicalConditionId,
                    medicationAdministration.PatientId,
                    medicationAdministration.EmployeeId);
                if (referenceError == null && await EmployeeIsInactive(medicationAdministration.EmployeeId))
                    referenceError = InactiveEmployeeMessage;
                if (referenceError != null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = referenceError;
                    ret.Message = referenceError;
                    return ret;
                }

                var now = SistemaDeCadastro.Domain.Utils.DateTimeUtils.NowSaoPaulo();

                var scheduled = medicationAdministration.ScheduledDateTime;
                if (scheduled == default || scheduled.TimeOfDay == TimeSpan.Zero)
                {
                    var mpcc = await _medicinePatientClinicalConditionRepository
                        .GetById(medicationAdministration.MedicinePatientClinicalConditionId);

                    if (mpcc?.AdministrationTime != null)
                    {
                        var baseDate = scheduled == default ? now.Date : scheduled.Date;
                        scheduled = baseDate.Add(mpcc.AdministrationTime.Value);
                    }
                    else if (scheduled == default)
                    {
                        scheduled = now;
                    }
                }

                var minutoInicio = new DateTime(scheduled.Year, scheduled.Month, scheduled.Day,
                    scheduled.Hour, scheduled.Minute, 0);
                var minutoFim = minutoInicio.AddMinutes(1);

                var jaExiste = await _medicationAdministrationRepository.FindBy(a =>
                    a.MedicinePatientClinicalConditionId == medicationAdministration.MedicinePatientClinicalConditionId &&
                    a.PatientId == medicationAdministration.PatientId &&
                    a.ScheduledDateTime >= minutoInicio &&
                    a.ScheduledDateTime < minutoFim);

                if (jaExiste.Any())
                {
                    ret.Success = false;
                    ret.IsBusinessExcpetion = true;
                    ret.Message = "Já existe esse medicamento cadastrado nesse horário.";
                    ret.ErrorMessage = "Já existe esse medicamento cadastrado nesse horário.";
                    return ret;
                }

                string status;
                if (string.IsNullOrWhiteSpace(medicationAdministration.Status))
                {
                    status = MedicationStatus.Administrado;
                }
                else
                {
                    var normalized = MedicationStatus.Normalize(medicationAdministration.Status);
                    if (normalized is null)
                    {
                        ret.Success = false;
                        ret.IsBusinessExcpetion = true;
                        ret.Message = ret.ErrorMessage = MedicationStatus.InvalidStatusMessage;
                        return ret;
                    }
                    status = normalized;
                }

                MedicationAdministration administration = new()
                {
                    MedicinePatientClinicalConditionId =
                        medicationAdministration.MedicinePatientClinicalConditionId,

                    PatientId =
                        medicationAdministration.PatientId,

                    EmployeeId =
                        medicationAdministration.EmployeeId,

                    ScheduledDateTime = scheduled,

                    AdministeredDateTime =
                        MedicationStatus.HasAdministrationTime(status)
                            ? medicationAdministration.AdministeredDateTime ?? now
                            : null,

                    Status = status,

                    Observations =
                        medicationAdministration.Observations ?? string.Empty,

                    CreatedAt = now
                };

                await _medicationAdministrationRepository.Create(administration);

                ret.Success = true;
                ret.Message = "Administração de medicamento registrada com sucesso.";
            }
            catch (Exception ex)
            {
                ret.Success = false;
                ret.ErrorMessage = ApiErrors.From(ex);
                ret.Message = ret.ErrorMessage;
            }

            return ret;
        }
        public async Task<ApiResponse> Update(UpdateMedicationAdministrationDTO medicationAdministration){
            ApiResponse ret = new();
            try
            {
                MedicationAdministration medicationAdministration1 = (await this._medicationAdministrationRepository.GetById(medicationAdministration.Id)).FirstOrDefault();
                if (medicationAdministration1 == null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Administração de medicamento não encontrada.";
                    ret.Message = ret.ErrorMessage;
                    return ret;
                }

                var referenceError = await ValidateReferences(
                    medicationAdministration.MedicinePatientClinicalConditionId,
                    medicationAdministration.PatientId,
                    medicationAdministration.EmployeeId);
                if (referenceError == null
                    && medicationAdministration.EmployeeId != medicationAdministration1.EmployeeId
                    && await EmployeeIsInactive(medicationAdministration.EmployeeId))
                    referenceError = InactiveEmployeeMessage;
                if (referenceError != null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = referenceError;
                    ret.Message = referenceError;
                    return ret;
                }

                var status = MedicationStatus.Normalize(medicationAdministration.Status);
                if (status is null)
                {
                    ret.Success = false;
                    ret.IsBusinessExcpetion = true;
                    ret.Message = ret.ErrorMessage = MedicationStatus.InvalidStatusMessage;
                    return ret;
                }

                medicationAdministration1.MedicinePatientClinicalConditionId =medicationAdministration.MedicinePatientClinicalConditionId;
                medicationAdministration1.PatientId = medicationAdministration.PatientId;
                medicationAdministration1.EmployeeId = medicationAdministration.EmployeeId;
                medicationAdministration1.ScheduledDateTime = medicationAdministration.ScheduledDateTime;
                medicationAdministration1.AdministeredDateTime =
                    MedicationStatus.HasAdministrationTime(status)
                        ? medicationAdministration.AdministeredDateTime
                          ?? medicationAdministration1.AdministeredDateTime
                          ?? SistemaDeCadastro.Domain.Utils.DateTimeUtils.NowSaoPaulo()
                        : null;
                medicationAdministration1.Status = status;
                medicationAdministration1.Observations = medicationAdministration.Observations;

                await this._medicationAdministrationRepository.Update(medicationAdministration1);
                ret.Success = true;
                ret.Message = "Administração de medicamento atualizada com sucesso.";
            }
            catch (Exception ex)
            {
                ret.Success = false;
                ret.ErrorMessage = ApiErrors.From(ex);
                ret.Message = ret.ErrorMessage;
            }
            return ret;
        }
        public async Task<ApiResponse> Delete(long id)
        {
            ApiResponse ret = new();
            try
            {
                MedicationAdministration? idToDelete = (await this._medicationAdministrationRepository.GetById(id)).FirstOrDefault();
                if (idToDelete == null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Administração de medicamento não encontrada.";
                    ret.Message = ret.ErrorMessage;
                    return ret;
                }

                await this._medicationAdministrationRepository.Delete(idToDelete);
                ret.Success = true;
                ret.Message = "Administração de medicamento excluída com sucesso.";
            }
            catch (Exception err)
            {
                ret.ErrorMessage = ApiErrors.From(err);
                ret.Success = false;
            }
            return ret;
        }
    }
}
