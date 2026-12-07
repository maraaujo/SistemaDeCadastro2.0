namespace SistemaDeCadastro.Domain.DataTransferObject
{
    public class ChangePasswordRequestDTO
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
