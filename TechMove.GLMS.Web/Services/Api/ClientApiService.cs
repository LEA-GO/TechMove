using System.Net;
using System.Net.Http.Json;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public class ClientApiService : IClientApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ClientApiService> _logger;

        public ClientApiService(HttpClient httpClient, ILogger<ClientApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var clients = await _httpClient.GetFromJsonAsync<List<ClientDto>>("api/clients", cancellationToken);
                return clients ?? new List<ClientDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch clients from API.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "Client list is currently unavailable. Please try again shortly.");
            }
        }

        public async Task<ClientDto> CreateAsync(CreateClientDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/clients", dto, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(cancellationToken);
                    throw new ApiException(response.StatusCode, $"Failed to create client: {body}");
                }

                return (await response.Content.ReadFromJsonAsync<ClientDto>(cancellationToken: cancellationToken))!;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Create client call failed.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "The client service is unavailable.");
            }
        }
    }
}
