using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SistemaDeCadastro.Domain.DataTransferObject
{
    public class AdminPlanOptionDTO
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("monthlyPrice")]
        public decimal MonthlyPrice { get; set; }
    }

    public class AdminInstitutionRowDTO
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("planId")]
        public long? PlanId { get; set; }

        [JsonPropertyName("plan")]
        public AdminPlanOptionDTO? Plan { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("monthlyRevenue")]
        public decimal MonthlyRevenue { get; set; }

        [JsonPropertyName("residents")]
        public int Residents { get; set; }

        [JsonPropertyName("adherencePct")]
        public double AdherencePct { get; set; }

        [JsonPropertyName("renewsAt")]
        public string? RenewsAt { get; set; }
    }

    public class AdminInstitutionsPageDTO
    {
        [JsonPropertyName("items")]
        public List<AdminInstitutionRowDTO> Items { get; set; } = new();

        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("perPage")]
        public int PerPage { get; set; }

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
