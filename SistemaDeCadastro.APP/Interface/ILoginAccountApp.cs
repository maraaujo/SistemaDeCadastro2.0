using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Models.Stage;

namespace SistemaDeCadastro.APP.Interface
{
    public interface ILoginAccountApp
    {
        Task<List<LoginAccountDTO>> GetAll();
        Task<LoginAccountDTO?> GetById(long id);
        Task<LoginAccountDTO?> GetByUserId(long userId);
        Task<ApiResponse> Create(CreateLoginAccountDTO entity);
        Task<ApiResponse> Update(UpdateLoginAccountDTO entity);
        Task<ApiResponse> Delete(long id);
    }
}
