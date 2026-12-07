using SistemaDeCadastro.Domain.Models.Stage;
using System.Threading.Tasks;

namespace SistemaDeCadastro.APP.Interface
{
    public interface IMaintenanceApp
    {
        Task<ApiResponse> GetSummary();

        Task<ApiResponse> DeleteAllPatients();

        Task<ApiResponse> ResetSystemData();
    }
}
