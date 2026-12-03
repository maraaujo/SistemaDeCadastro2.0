using System;
using System.Linq;

namespace SistemaDeCadastro.Domain.Utils
{
    public static class MedicationStatus
    {
        public static readonly string[] Administered =
        {
            "Administrado", "Administrada", "Realizado", "Realizada",
            "Ministrado", "Ministrada", "Administered"
        };

        public static readonly string[] NotAdministered =
        {
            "Não administrado", "Nao administrado", "Não administrada", "Nao administrada",
            "Cancelado", "Cancelada", "NotAdministered", "Not administered",
            "Canceled", "Cancelled"
        };

        public static bool IsAdministered(string? status) =>
            !string.IsNullOrWhiteSpace(status) &&
            Administered.Any(s => s.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase));

        public static bool IsNotAdministered(string? status) =>
            !string.IsNullOrWhiteSpace(status) &&
            NotAdministered.Any(s => s.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase));

        public static bool WasGiven(string? status, DateTime? administeredDateTime) =>
            !IsNotAdministered(status) &&
            (administeredDateTime != null || IsAdministered(status));
    }
}
