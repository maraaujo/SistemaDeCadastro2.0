using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Filters;
using SistemaDeCadastro.Domain.Models.Stage;
using SistemaDeCadastro.Domain.Pageds;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaDeCadastro.Infra.Interface
{
    public interface IMedicinePatientClinicalConditionRepository : IBaseRepository<MedicinePatientClinicalCondition>
    {
        Task<MedicinePatientClinicalCondition?> GetById(long id);
        Task<List<MedicinePatientClinicalCondition>> GetByPatientClinicalConditionId(long patientClinicalConditionId);
        Task<PagedMedicinePatientClinicalConditionDTO> GetMedicinePatientClinicalConditionByFilter(MedicinePatientClinicalConditionFilterDTO filter);

        // Remove TODOS os medicamentos programados de TODAS as instituicoes
        // (ignora o filtro de tenant). Uso exclusivo do administrador da plataforma.
        Task<int> DeleteAllGlobal();
        Task LogGlobalCleanup(long userId, string? ipAddress, int scheduledRemoved, int administrationsRemoved);
    }
}
