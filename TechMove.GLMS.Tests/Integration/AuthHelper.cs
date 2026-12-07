using System.Net.Http.Headers;
using System.Net.Http.Json;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Tests.Integration
{
    public static class AuthHelper
    {
        public static async Task<HttpClient> CreateAuthenticatedClientAsync(GlmsApiFactory factory)
        {
            var client = factory.CreateClient();

            var loginResponse = await client.PostAsJsonAsync("/api/auth/login",
                new LoginRequestDto { Username = "admin", Password = "Admin@123" });

            loginResponse.EnsureSuccessStatusCode();
            var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", body!.Token);

            return client;
        }
    }
}
