using System.Text.Json.Serialization;

namespace TechMove.GLMS.Shared.DTOs
{
    public class CurrencyApiResponse
    {
        [JsonPropertyName("rates")]
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }

    public class CurrencyConversionResultDto
    {
        public decimal UsdAmount { get; set; }
        public decimal ZarAmount { get; set; }
        public decimal Rate { get; set; }
    }
}
