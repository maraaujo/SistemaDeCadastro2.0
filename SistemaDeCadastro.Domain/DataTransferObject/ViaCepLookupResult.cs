namespace SistemaDeCadastro.Domain.DataTransferObject
{
    public enum ViaCepStatus
    {
        Success,
        InvalidCep,
        NotFound,
        Unavailable
    }

    public class ViaCepLookupResult
    {
        public ViaCepStatus Status { get; init; }
        public ViaCepAddressDTO? Address { get; init; }

        public bool IsSuccess => Status == ViaCepStatus.Success;

        public static ViaCepLookupResult Success(ViaCepAddressDTO address) =>
            new() { Status = ViaCepStatus.Success, Address = address };

        public static ViaCepLookupResult InvalidCep() =>
            new() { Status = ViaCepStatus.InvalidCep };

        public static ViaCepLookupResult NotFound() =>
            new() { Status = ViaCepStatus.NotFound };

        public static ViaCepLookupResult Unavailable() =>
            new() { Status = ViaCepStatus.Unavailable };
    }
}
