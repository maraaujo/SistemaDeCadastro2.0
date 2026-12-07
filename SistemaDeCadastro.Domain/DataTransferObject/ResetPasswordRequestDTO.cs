namespace SistemaDeCadastro.Domain.DataTransferObject
{
    public class ResetPasswordRequestDTO
    {
        public string Email { get; set; }
        public string Code { get; set; }
        public string NewPassword { get; set; }
    }
}
