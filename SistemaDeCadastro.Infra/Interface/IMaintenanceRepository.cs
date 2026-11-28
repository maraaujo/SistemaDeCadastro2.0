using SistemaDeCadastro.Domain.DataTransferObject;
using System.Threading.Tasks;

namespace SistemaDeCadastro.Infra.Interface
{
    public interface IMaintenanceRepository
    {
        Task<MaintenanceCountsDTO> GetSummary();

        Task<MaintenanceCountsDTO> DeleteAllPatients(long? userId, string? ipAddress);

        Task<MaintenanceCountsDTO> ResetSystemData(long? userId, string? ipAddress);
    }
}
