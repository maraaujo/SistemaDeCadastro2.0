using System.Text.Json.Serialization;

namespace SistemaDeCadastro.Domain.DataTransferObject
{
    public class AdminRevenueTrendPointDTO
    {
        [JsonPropertyName("month")]
        public string Month { get; set; } = string.Empty;

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }
    }

    public class AdminSubscriptionMovementPointDTO
    {
        [JsonPropertyName("month")]
        public string Month { get; set; } = string.Empty;

        [JsonPropertyName("new")]
        public int New { get; set; }

        [JsonPropertyName("canceled")]
        public int Canceled { get; set; }
    }

    public class AdminRevenueByPlanDTO
    {
        [JsonPropertyName("plan")]
        public string Plan { get; set; } = string.Empty;

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("accounts")]
        public int Accounts { get; set; }

        [JsonPropertyName("percentage")]
        public double Percentage { get; set; }
    }

    public class AdminSubscriptionStatusDTO
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
