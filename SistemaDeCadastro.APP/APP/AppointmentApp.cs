using SistemaDeCadastro.APP.Interface;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Filters;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Pageds;
using SistemaDeCadastro.Infra.Interface;

namespace SistemaDeCadastro.APP.APP
{
    public class AppointmentApp : IAppointmentApp
    {
        private readonly IAppointmentRepository _repo;
        private readonly IPatientRepository _patientRepository;
        private readonly ICurrentUserServiceContext _currentUserService;

        public AppointmentApp(IAppointmentRepository repo, IPatientRepository patientRepository, ICurrentUserServiceContext currentUserService)
        {
            _repo = repo;
            _patientRepository = patientRepository;
            _currentUserService = currentUserService;
        }

        public async Task<List<AppointmentListDTO>> GetAllAppointment() => await _repo.GetAllAppointment();

        public async Task<AppointmentDTO?> GetById(long id) => await _repo.GetById(id);

        public async Task<ApiResponse> Create(CreateAppointmentDTO entity)
        {
            var ret = new ApiResponse();
            try
            {
                if (entity == null || entity.PatientId <= 0 )
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Paciente não informado";
                    return ret;
                }

                var institutionId = _currentUserService.InstitutionId;

                if (!institutionId.HasValue)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Não foi possível identificar a instituição do usuário logado.";
                    return ret;
                }

                var patient = (await _patientRepository.GetPatientById(entity.PatientId)).FirstOrDefault();

                if (patient == null || patient.InstitutionId != institutionId.Value)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Paciente não encontrado para a instituição do usuário logado.";
                    return ret;
                }

                // Atribui os valores do DTO para a entidade Appointment e forçar InstitutionId vindo do usuário logado
                var appointment = new Appointment
                {
                    UserId = entity.UserId,
                    PatientId = entity.PatientId,
                    AppointmentType = entity.AppointmentType,
                    DateTime = entity.DateTime,
                    Responsible = entity.Responsible,
                    Status = entity.Status,
                    Observations = entity.Observations,
                    InstitutionId = institutionId.Value
                };

                await _repo.Create(appointment);
                ret.Success = true;
            }
            catch (Exception ex)
            {
                ret.Success = false;
                ret.ErrorMessage = ApiErrors.From(ex);
            }
            return ret;
        }

        public async Task<ApiResponse> Update(UpdateAppointmentDTO entity)
        {
            var ret = new ApiResponse();
            try
            {

                var existingAppointment = (await _repo.FindBy(a => a.Id == entity.Id)).FirstOrDefault();
                if (existingAppointment == null)
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Agendamento não encontrado";
                    return ret;
                }

                // O acolhido informado tambem precisa ser da instituicao do usuario
                // (o repositorio de pacientes ja aplica o filtro de instituicao).
                if (entity.PatientId != existingAppointment.PatientId &&
                    !await _patientRepository.Any(p => p.Id == entity.PatientId))
                {
                    ret.Success = false;
                    ret.ErrorMessage = "Paciente não encontrado para a instituição do usuário logado.";
                    return ret;
                }

                // Atualiza os campos do agendamento existente com os valores do DTO
                existingAppointment.PatientId = entity.PatientId;
                existingAppointment.AppointmentType = entity.AppointmentType;
                existingAppointment.DateTime = entity.DateTime;
                existingAppointment.Responsible = entity.Responsible;
                existingAppointment.Status = entity.Status;
                existingAppointment.Observations = entity.Observations;

                await _repo.Update(existingAppointment);
                ret.Success = true;

            }
            catch (Exception ex)
            {
                ret.Success = false;
                ret.ErrorMessage = ApiErrors.From(ex);
            }
            return ret;
        }

        public async Task<ApiResponse> Delete(long id)
        {
            var ret = new ApiResponse();
            try { var e = (await _repo.FindBy(a => a.Id == id)).FirstOrDefault(); if (e == null) { ret.Success = false; ret.ErrorMessage = "Agendamento não encontrado."; return ret; } await _repo.Delete(e); ret.Success = true; } catch (Exception ex) { ret.Success = false; ret.ErrorMessage = ApiErrors.From(ex); }
            return ret;
        }
        public async Task<PagedAppointmentDTO> GetPagedAppointmentByFilter(AppointmentFilterDTO filter)
        {
            return await _repo.GetPagedAppointmentByFilter(filter);
        }

    }
}
