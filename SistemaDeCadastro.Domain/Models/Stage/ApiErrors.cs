using System;
using Microsoft.Extensions.Logging;

namespace SistemaDeCadastro.Domain.Models.Stage
{
    public static class ApiErrors
    {
        public const string GenericMessage = "Não foi possível concluir a operação. Tente novamente mais tarde.";

        public static ILogger? Logger { get; set; }

        public static string From(Exception ex)
        {
            var code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

            if (Logger != null)
                Logger.LogError(ex, "Erro inesperado (código {ErrorCode})", code);
            else
                Console.Error.WriteLine($"[ERRO {code}] {DateTime.UtcNow:O} {ex}");

            return $"{GenericMessage} (código {code})";
        }
    }
}
