using System.Net;
using System.Net.Http.Json;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public class ServiceRequestApiService : IServiceRequestApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ServiceRequestApiService> _logger;

        public ServiceRequestApiService(HttpClient httpClient, ILogger<ServiceRequestApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ServiceRequestDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var requests = await _httpClient.GetFromJsonAsync<List<ServiceRequestDto>>("api/service-requests", cancellationToken);
                return requests ?? new List<ServiceRequestDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch service requests.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "Service requests are currently unavailable.");
            }
        }

        public async Task<ServiceRequestDto> CreateAsync(CreateServiceRequestDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/service-requests", dto, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(cancellationToken);
                    throw new ApiException(response.StatusCode, $"Failed to create service request: {body}");
                }

                return (await response.Content.ReadFromJsonAsync<ServiceRequestDto>(cancellationToken: cancellationToken))!;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Create service request call failed.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "The service request service is unavailable.");
            }
        }

        public async Task<CurrencyConversionResultDto?> GetConversionAsync(decimal usd, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/currency/convert?usd={usd}", cancellationToken);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<CurrencyConversionResultDto>(cancellationToken: cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Currency conversion call failed.");
                return null;
            }
        }
    }
}
