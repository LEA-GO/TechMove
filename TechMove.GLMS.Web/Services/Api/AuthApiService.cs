using System.Net;
using System.Net.Http.Json;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public class AuthApiService : IAuthApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthApiService> _logger;

        public AuthApiService(HttpClient httpClient, ILogger<AuthApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return null;

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Login call to API failed.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "The authentication service is currently unavailable.");
            }
        }
    }
}
