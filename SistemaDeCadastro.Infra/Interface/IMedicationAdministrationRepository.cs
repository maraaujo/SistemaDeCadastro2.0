using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Filters;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Pageds;

namespace SistemaDeCadastro.Infra.Interface
{
    public interface IMedicationAdministrationRepository : IBaseRepository<MedicationAdministration>
    {
        Task<PagedMedicationAdministrationDTO> GetMedicationAdministrationByFilter(MedicationAdministrationFilterDTO filter);
        Task<List<MedicationAdministration>> GetById(long ind);
        Task<List<MedicationAdministration>> GetMedicationAdministrationByStatus(string status);
        Task<List<MedicineReminderDTO>> GetMedicineReminders();
        Task<List<DailyMedicationReportItemDTO>> GetDailyMedicationReport(DateTime? referenceDate, long? patientId);

        // Remove TODAS as administracoes de TODAS as instituicoes (ignora o filtro de
        // tenant). Uso exclusivo do administrador da plataforma.
        Task<int> DeleteAllGlobal();
    }
}
