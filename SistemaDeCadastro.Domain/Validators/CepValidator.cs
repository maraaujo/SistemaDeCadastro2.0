using System.Linq;

namespace SistemaDeCadastro.Domain.Validators
{
    public static class CepValidator
    {
        public const string MensagemInvalido = "CEP inválido.";

        public static string Normalize(string? cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                return string.Empty;

            return new string(cep.Where(char.IsDigit).ToArray());
        }

        public static bool IsValid(string? cep)
        {
            var digits = Normalize(cep);

            if (digits.Length != 8)
                return false;

            if (digits.All(c => c == '0'))
                return false;

            return true;
        }
    }
}
