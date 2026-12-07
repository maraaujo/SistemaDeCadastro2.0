using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using SistemaDeCadastro.Domain.DataTransferObject;
using SistemaDeCadastro.Domain.Validators;
using SistemaDeCadastro.Infra.Interface;

namespace SistemaDeCadastro.Infra.Services
{
    public class ViaCepClient : IViaCepClient
    {
        public const string HttpClientName = "ViaCep";

        private readonly HttpClient _httpClient;

        public ViaCepClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ViaCepLookupResult> GetAddressByCepAsync(string? cep, CancellationToken cancellationToken = default)
        {
            if (!CepValidator.IsValid(cep))
                return ViaCepLookupResult.InvalidCep();

            var normalized = CepValidator.Normalize(cep);

            try
            {
                var address = await _httpClient.GetFromJsonAsync<ViaCepAddressDTO>(
                    $"ws/{normalized}/json/", cancellationToken);

                if (address == null || address.Erro)
                    return ViaCepLookupResult.NotFound();

                return ViaCepLookupResult.Success(address);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return ViaCepLookupResult.Unavailable();
            }
            catch (HttpRequestException)
            {
                return ViaCepLookupResult.Unavailable();
            }
        }
    }
}
