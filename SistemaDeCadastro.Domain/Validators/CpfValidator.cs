using System.Linq;

namespace SistemaDeCadastro.Domain.Validators
{
    public static class CpfValidator
    {
        public const string MensagemInvalido = "CPF inválido.";

        public static string Normalize(string? cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return string.Empty;

            return new string(cpf.Where(char.IsDigit).ToArray());
        }

        public static bool IsValid(string? cpf)
        {
            var digits = Normalize(cpf);

            if (digits.Length != 11)
                return false;

            if (digits.Distinct().Count() == 1)
                return false;

            var numbers = digits.Select(c => c - '0').ToArray();

            var firstCheck = CalculateCheckDigit(numbers, 9, 10);
            if (numbers[9] != firstCheck)
                return false;

            var secondCheck = CalculateCheckDigit(numbers, 10, 11);
            if (numbers[10] != secondCheck)
                return false;

            return true;
        }

        private static int CalculateCheckDigit(int[] numbers, int length, int startWeight)
        {
            var sum = 0;
            var weight = startWeight;

            for (var i = 0; i < length; i++)
            {
                sum += numbers[i] * weight;
                weight--;
            }

            var remainder = sum % 11;
            return remainder < 2 ? 0 : 11 - remainder;
        }
    }
}
