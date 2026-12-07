using System.Net.Http.Json;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Services.Currency
{
    public class ExchangeRateApiStrategy : ICurrencyStrategy
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ExchangeRateApiStrategy> _logger;

        public ExchangeRateApiStrategy(HttpClient httpClient, ILogger<ExchangeRateApiStrategy> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<CurrencyApiResponse>("latest/USD", cancellationToken);
                if (response != null && response.Rates.TryGetValue("ZAR", out var rate) && rate > 0)
                    return rate;

                _logger.LogWarning("Currency API returned no ZAR rate; falling back to default rate.");
                return 18.50m;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Currency API call failed; falling back to default rate.");
                return 18.50m;
            }
        }
    }
}
