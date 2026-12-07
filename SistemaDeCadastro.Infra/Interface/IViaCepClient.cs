using System.Threading;
using System.Threading.Tasks;
using SistemaDeCadastro.Domain.DataTransferObject;

namespace SistemaDeCadastro.Infra.Interface
{
    public interface IViaCepClient
    {
        Task<ViaCepLookupResult> GetAddressByCepAsync(string? cep, CancellationToken cancellationToken = default);
    }
}
