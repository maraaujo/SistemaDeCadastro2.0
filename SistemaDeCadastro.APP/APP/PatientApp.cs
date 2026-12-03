using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Pageds;
using SistemaDeCadastro.Domain.Validators;
using SistemaDeCadastro.Infra.Interface;

namespace SistemaDeCadastro.APP.APP
{
    public class PatientApp : IPatientApp
    {
        private readonly IPatientRepository _patientRepository;
        private readonly ICurrentUserServiceContext _currentUserService;
        private readonly IResponsibleRepository _responsibleRepository;
        private readonly IPatientEmployeeRepository _patientEmployeeRepository;
        private readonly IPatientClinicalConditionRepository _patientClinicalConditionRepository;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMedicineRepository _medicineRepository;
        private readonly IMedicinePatientClinicalConditionRepository _medicinePatientClinicalConditionRepository;
        private readonly IEmployeeRepository _employeeRepository;
        public PatientApp(
            IPatientRepository patientRepository,
            IResponsibleRepository responsibleRepository,
            IPatientEmployeeRepository patientEmployeeRepository,
            IPatientClinicalConditionRepository patientClinicalConditionRepository,
            IAppointmentRepository appointmentRepository,
            IPaymentRepository paymentRepository,
            IMedicinePatientClinicalConditionRepository medicinePatientClinicalConditionRepository,
            IMedicineRepository _medicineRepository,
            ICurrentUserServiceContext currentUserService,
            IEmployeeRepository employeeRepository
            )
        {
            this._employeeRepository = employeeRepository;
            this._patientRepository = patientRepository;
            this._responsibleRepository = responsibleRepository;
            this._patientEmployeeRepository = patientEmployeeRepository;
            this._patientClinicalConditionRepository = patientClinicalConditionRepository;
            this._appointmentRepository = appointmentRepository;
            this._paymentRepository = paymentRepository;
            this._medicineRepository = _medicineRepository;
           this._medicinePatientClinicalConditionRepository = medicinePatientClinicalConditionRepository;
           this._currentUserService = currentUserService;
        }

        private async Task<string?> ValidateMedicineReferences(IEnumerable<(long MedicineId, long? ResponsibleEmployeeId)>? items)
        {
            if (items == null)
                return null;

            foreach (var (medicineId, employeeId) in items)
            {
                if (medicineId != 0 && !await _medicineRepository.Any(m => m.Id == medicineId))
                    return "Medicamento não encontrado para a instituição do usuário logado.";

                if (employeeId is > 0 && !await _employeeRepository.Any(e => e.Id == employeeId.Value))
                    return "Funcionário não encontrado para a instituição do usuário logado.";
            }

            return null;
        }

        public async Task<List<Patient>> GetAllPatients()
            => await _patientRepository.GetAllReadOnly();

        public async Task<List<Patient>> GetPatientById(long id)
            => await _patientRepository.GetPatientById(id);
        public async Task<PagedPatientDTO> FilterPatient(PatientFilterDTO filter)
            => await _patientRepository.FilterPatient(filter);

        public async Task<DetailsPatientDTO?> DetailsPatient(long id) =>
            await _patientRepository.DetailsPatient(id);

        public async Task<ApiResponse> CreatePatient(CreatePatientDTO patient)
        {
            ApiResponse ret = new();
            try
            {
                var institutionId = _currentUserService.InstitutionId;

                if (!institutionId.HasValue)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Não foi possível identificar a instituição do usuário logado.";
                    return ret;
                }
                if (!string.IsNullOrWhiteSpace(patient.Cpf))
                {
                    if (!CpfValidator.IsValid(patient.Cpf))
                    {
                        ret.Success = false;
                        ret.ErrorMessage = CpfValidator.MensagemInvalido;
                        return ret;
                    }

                    patient.Cpf = CpfValidator.Normalize(patient.Cpf);

                    var existingPatient = await _patientRepository.FindPatientByCPF(patient.Cpf, institutionId.Value);
                    if (existingPatient != null)
                    {
                        ret.Success = false;
                        ret.ErrorMessage = "CPF já é atribuido a outro paciente";
                        return ret;
                    }
                }

                if (patient.Responsibles != null)
                {
                    foreach (var responsibleDto in patient.Responsibles)
                    {
                        if (!string.IsNullOrWhiteSpace(responsibleDto.Phone) &&
                            !PhoneValidator.IsValid(responsibleDto.Phone))
                        {
                            ret.Success = false;
                            ret.ErrorMessage = PhoneValidator.MensagemInvalido;
                            return ret;
                        }
                    }
                }

                var referenceError = await ValidateMedicineReferences(
                    patient.ScheduledMedicines?.Select(m => (m.MedicineId, m.ResponsibleEmployeeId)));
                if (referenceError != null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = referenceError;
                    return ret;
                }
                var clinicalConditionMap = new Dictionary<long, long>();
                if (patient.Id == 0)
                {
                    var newPatient = new Patient
                    {
                        Name = patient.Name,
                        BirthDate = patient.BirthDate,
                        Gender = patient.Gender,
                        Cpf = patient.Cpf,
                        Observations = patient.Observations,
                        CreatedAt = DateTime.Now,
                        InstitutionId = institutionId.Value,
                        BloodTypeId = patient.BloodTypeId
                    };

                    await _patientRepository.CreatePatient(newPatient);

                    if (patient.Responsibles != null && patient.Responsibles.Any())
                    {
                        foreach (var resposibleDto in patient.Responsibles)
                        {
                            var responsible = new Responsible
                            {
                                PatientId = newPatient.Id,
                                Name = resposibleDto.Name,
                                Phone = string.IsNullOrWhiteSpace(resposibleDto.Phone)
                                    ? resposibleDto.Phone
                                    : PhoneValidator.Normalize(resposibleDto.Phone),
                                Relationship = resposibleDto.Relationship,
                                Address = resposibleDto.Address
                            };
                            await _responsibleRepository.Create(responsible);
                        }

                    }
                    if (patient.ClinicalConditions != null && patient.ClinicalConditions.Any())
                    {
                        foreach (var clinicalCoDto in patient.ClinicalConditions)
                        {
                            var newClinical = new PatientClinicalCondition
                            {
                                PatientId = newPatient.Id,
                                ClinicalConditionId = clinicalCoDto.ClinicalConditionId,
                                DiagnosisDate = clinicalCoDto.DiagnosisDate,
                                Observations = clinicalCoDto.Observations
                            };
                            await _patientClinicalConditionRepository.Create(newClinical);
                            clinicalConditionMap[clinicalCoDto.ClinicalConditionId] = newClinical.Id;
                        }
                    }

                    if (patient.ScheduledMedicines != null && patient.ScheduledMedicines.Any())
                    {
                        foreach (var medicineDto in patient.ScheduledMedicines)
                        {
                            if (!clinicalConditionMap.TryGetValue(medicineDto.ClinicalConditionId, out var patientClinicalConditionId))
                            {
                                if (clinicalConditionMap.Count == 0)
                                {
                                    ret.Success = false;
                                    ret.ErrorMessage = "Não é possível cadastrar medicamento sem uma condição clínica associada.";
                                    return ret;
                                }
                                patientClinicalConditionId = clinicalConditionMap.Values.First();
                            }

                            var newMedicine = new MedicinePatientClinicalCondition
                            {
                                PatientClinicalConditionId = patientClinicalConditionId,
                                MedicineId = medicineDto.MedicineId,
                                ResponsibleEmployeeId = medicineDto.ResponsibleEmployeeId is > 0 ? medicineDto.ResponsibleEmployeeId : null,
                                Frequency = medicineDto.Frequency,
                                StartDate = medicineDto.StartDate,
                                EndDate = medicineDto.EndDate,
                                Observations = medicineDto.Observations,
                                AdministrationTime = medicineDto.AdministrationTime,
                                PrescribedDosage = medicineDto.PrescribedDosage
                            };
                            await _medicinePatientClinicalConditionRepository.Create(newMedicine);
                        }

                    }

                    ret.Success = true;
                    return ret;
                }

                ret.Success = false;
                ret.ErrorMessage = "Id inválido para criação de paciente.";
            }

            catch (Exception err)
            {
                ret.ErrorMessage = ApiErrors.From(err);
                ret.Success = false;
            }

            return ret;
        }

        public async Task<ApiResponse> UpdatePatient(PatientDTO patient)
        {
            ApiResponse ret = new();

            try
            {
                var updatePatient =
                    await _patientRepository.GetByIdWithRelations(patient.Id);

                if (updatePatient == null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Paciente não encontrado.";
                    return ret;
                }

                if (patient.Responsibles != null)
                {
                    foreach (var responsibleDto in patient.Responsibles)
                    {
                        if (!string.IsNullOrWhiteSpace(responsibleDto.Phone) &&
                            !PhoneValidator.IsValid(responsibleDto.Phone))
                        {
                            ret.Success = false;
                            ret.ErrorMessage = PhoneValidator.MensagemInvalido;
                            return ret;
                        }
                    }
                }

                var referenceError = await ValidateMedicineReferences(
                    patient.ScheduledMedicines?.Select(m => (m.MedicineId, m.ResponsibleEmployeeId)));
                if (referenceError != null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = referenceError;
                    return ret;
                }

                if (!string.IsNullOrWhiteSpace(patient.Name))
                    updatePatient.Name = patient.Name;

                if (patient.BloodTypeId.HasValue && patient.BloodTypeId.Value != 0)
                    updatePatient.BloodTypeId = patient.BloodTypeId.Value;

                if (patient.BirthDate.HasValue)
                    updatePatient.BirthDate = patient.BirthDate.Value;

                if (!string.IsNullOrWhiteSpace(patient.Gender))
                    updatePatient.Gender = patient.Gender;

                if (!string.IsNullOrWhiteSpace(patient.Cpf))
                {
                    if (!CpfValidator.IsValid(patient.Cpf))
                    {
                        ret.Success = false;
                        ret.ErrorMessage = CpfValidator.MensagemInvalido;
                        return ret;
                    }

                    updatePatient.Cpf = CpfValidator.Normalize(patient.Cpf);
                }

                if (!string.IsNullOrWhiteSpace(patient.Observations))
                    updatePatient.Observations = patient.Observations;

                var patientConditions = updatePatient.PatientClinicalConditions.ToList();
                var patientMedicines = patientConditions
                    .SelectMany(x => x.Medicines ?? Enumerable.Empty<MedicinePatientClinicalCondition>())
                    .ToList();

                var responsiblesToRemove = patient.Responsibles == null
                    ? new List<Responsible>()
                    : updatePatient.Responsibles
                        .Where(r => patient.Responsibles.All(d => d.Id != r.Id))
                        .ToList();

                var conditionsToRemove = patient.ClinicalConditions == null
                    ? new List<PatientClinicalCondition>()
                    : patientConditions
                        .Where(c => patient.ClinicalConditions.All(d => d.Id != c.Id))
                        .ToList();

                var medicinesToRemove = patient.ScheduledMedicines == null
                    ? new List<MedicinePatientClinicalCondition>()
                    : patientMedicines
                        .Where(m => patient.ScheduledMedicines.All(d =>
                            d.Id != m.Id &&
                            !(d.Id == 0 && d.MedicineId == m.MedicineId && d.AdministrationTime == m.AdministrationTime)))
                        .ToList();

                var removedConditionIds = conditionsToRemove.Select(c => c.Id).ToHashSet();
                var keptMedicinesOfRemovedConditions = patientMedicines
                    .Where(m => removedConditionIds.Contains(m.PatientClinicalConditionId) && !medicinesToRemove.Contains(m))
                    .ToList();

                if (patient.ScheduledMedicines != null && keptMedicinesOfRemovedConditions.Any())
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Remova os medicamentos programados da condição clínica antes de removê-la.";
                    return ret;
                }

                medicinesToRemove.AddRange(keptMedicinesOfRemovedConditions);

                patientConditions.RemoveAll(c => removedConditionIds.Contains(c.Id));
                patientMedicines.RemoveAll(m => medicinesToRemove.Contains(m));

                if (patient.ScheduledMedicines != null && patient.ScheduledMedicines.Any())
                {
                    if (patient.ScheduledMedicines.Any(m =>
                            m.Id != 0 && patientMedicines.All(x => x.Id != m.Id)))
                    {
                        ret.Success = false;
                        ret.ErrorMessage = "Medicamento programado não encontrado para este acolhido.";
                        return ret;
                    }

                    var hasCondition = patientConditions.Any()
                        || (patient.ClinicalConditions != null && patient.ClinicalConditions.Any());
                    if (!hasCondition)
                    {
                        ret.Success = false;
                        ret.ErrorMessage = "Não é possível cadastrar medicamento sem uma condição clínica associada.";
                        return ret;
                    }
                }

                await _patientRepository.ExecuteInTransaction(async () =>
                {
                    await _patientRepository.Update(updatePatient);

                    if (patient.Responsibles != null)
                    {
                        foreach (var responsibleDto in patient.Responsibles)
                        {
                            var existingResponsible =
                                updatePatient.Responsibles
                                    .FirstOrDefault(r => r.Id == responsibleDto.Id);

                            if (existingResponsible != null)
                            {
                                if (!string.IsNullOrWhiteSpace(responsibleDto.Name))
                                    existingResponsible.Name = responsibleDto.Name;

                                if (!string.IsNullOrWhiteSpace(responsibleDto.Phone))
                                    existingResponsible.Phone = PhoneValidator.Normalize(responsibleDto.Phone);

                                if (!string.IsNullOrWhiteSpace(responsibleDto.Relationship))
                                    existingResponsible.Relationship = responsibleDto.Relationship;

                                if (!string.IsNullOrWhiteSpace(responsibleDto.Address))
                                    existingResponsible.Address = responsibleDto.Address;

                                await _responsibleRepository.Update(existingResponsible);
                            }
                            else
                            {
                                var newResponsible = new Responsible
                                {
                                    PatientId = updatePatient.Id,
                                    Name = responsibleDto.Name,
                                    Phone = string.IsNullOrWhiteSpace(responsibleDto.Phone)
                                        ? responsibleDto.Phone
                                        : PhoneValidator.Normalize(responsibleDto.Phone),
                                    Relationship = responsibleDto.Relationship,
                                    Address = responsibleDto.Address
                                };

                                await _responsibleRepository.Create(newResponsible);
                            }
                        }
                    }

                    if (patient.ClinicalConditions != null)
                    {
                        foreach (var conditionDto in patient.ClinicalConditions)
                        {
                            var existingCondition =
                                updatePatient.PatientClinicalConditions
                                    .FirstOrDefault(x => x.Id == conditionDto.Id);

                            if (existingCondition != null)
                            {
                                if (conditionDto.ClinicalConditionId != 0)
                                    existingCondition.ClinicalConditionId =
                                        conditionDto.ClinicalConditionId;

                                if (conditionDto.DiagnosisDate.HasValue)
                                    existingCondition.DiagnosisDate =
                                        conditionDto.DiagnosisDate.Value;

                                if (conditionDto.Observations != null)
                                    existingCondition.Observations =
                                        conditionDto.Observations;

                                await _patientClinicalConditionRepository
                                    .Update(existingCondition);
                            }
                            else
                            {
                                var newCondition = new PatientClinicalCondition
                                {
                                    PatientId = updatePatient.Id,
                                    ClinicalConditionId =
                                        conditionDto.ClinicalConditionId,

                                    DiagnosisDate =
                                        conditionDto.DiagnosisDate,

                                    Observations =
                                        conditionDto.Observations
                                };

                                await _patientClinicalConditionRepository
                                    .Create(newCondition);
                                patientConditions.Add(newCondition);
                            }
                        }
                    }

                    if (patient.ScheduledMedicines != null)
                    {
                        foreach (var medicineDto in patient.ScheduledMedicines)
                        {
                            var existingMedicine = medicineDto.Id != 0
                                ? patientMedicines.FirstOrDefault(x => x.Id == medicineDto.Id)
                                : patientMedicines.FirstOrDefault(x =>
                                    x.MedicineId == medicineDto.MedicineId &&
                                    x.AdministrationTime == medicineDto.AdministrationTime);

                            if (existingMedicine != null)
                            {
                                if (medicineDto.MedicineId != 0)
                                    existingMedicine.MedicineId =
                                        medicineDto.MedicineId;

                                    existingMedicine.ResponsibleEmployeeId =
                                        medicineDto.ResponsibleEmployeeId is > 0 ? medicineDto.ResponsibleEmployeeId : null;

                                if (medicineDto.Frequency != null)
                                    existingMedicine.Frequency =
                                        medicineDto.Frequency;

                                if (medicineDto.StartDate.HasValue)
                                    existingMedicine.StartDate =
                                        medicineDto.StartDate.Value;

                                if (medicineDto.EndDate.HasValue)
                                    existingMedicine.EndDate =
                                        medicineDto.EndDate.Value;

                                if (medicineDto.Observations != null)
                                    existingMedicine.Observations =
                                        medicineDto.Observations;

                                if (medicineDto.AdministrationTime != null)
                                    existingMedicine.AdministrationTime =
                                        medicineDto.AdministrationTime;

                                if (medicineDto.PrescribedDosage != null)
                                    existingMedicine.PrescribedDosage =
                                        medicineDto.PrescribedDosage;

                                await _medicinePatientClinicalConditionRepository
                                    .Update(existingMedicine);
                            }
                            else
                            {
                                var targetCondition =
                                    patientConditions.FirstOrDefault(c =>
                                        medicineDto.PatientClinicalConditionId != 0 &&
                                        c.Id == medicineDto.PatientClinicalConditionId)
                                    ?? patientConditions.FirstOrDefault(c =>
                                        c.ClinicalConditionId == medicineDto.ClinicalConditionId)
                                    ?? patientConditions.First();

                                var newMedicine =
                                    new MedicinePatientClinicalCondition
                                    {
                                        PatientClinicalConditionId = targetCondition.Id,

                                        MedicineId =
                                            medicineDto.MedicineId,

                                        ResponsibleEmployeeId =
                                            medicineDto.ResponsibleEmployeeId is > 0 ? medicineDto.ResponsibleEmployeeId : null,

                                        Frequency =
                                            medicineDto.Frequency,

                                        StartDate =
                                            medicineDto.StartDate,

                                        EndDate =
                                            medicineDto.EndDate,

                                        Observations =
                                            medicineDto.Observations,

                                        AdministrationTime =
                                            medicineDto.AdministrationTime,

                                        PrescribedDosage =
                                            medicineDto.PrescribedDosage
                                    };

                                await _medicinePatientClinicalConditionRepository
                                    .Create(newMedicine);
                                patientMedicines.Add(newMedicine);
                            }
                        }
                    }
                    await _patientRepository.RemovePatientItems(responsiblesToRemove, conditionsToRemove, medicinesToRemove);
                });

                ret.Success = true;
            }
            catch (Exception err)
            {
                ret.ErrorMessage = ApiErrors.From(err);
                ret.Success = false;
            }

            return ret;
        }
        public async Task<ApiResponse> DeletePatient(long id)
        {
            ApiResponse ret = new();

            try
            {
                var deletePatient = (await _patientRepository.FindBy(p => p.Id == id)).FirstOrDefault();
                if (deletePatient == null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Acolhido não encontrado.";
                    return ret;
                }

                await _patientRepository.DeletePatientWithDependencies(deletePatient);
                ret.Success = true;

            }
            catch (Exception err)
            {
                ret.ErrorMessage = ApiErrors.From(err);
                ret.Success = false;
            }

            return ret;
        }
        public async Task GetPatientByAny(string patient) =>
            await this._patientRepository.GetPatientByAny(patient);

    }
}

