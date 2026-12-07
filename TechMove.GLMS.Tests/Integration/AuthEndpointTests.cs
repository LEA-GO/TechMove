using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Tests.Integration
{
    public class AuthEndpointTests : IClassFixture<GlmsApiFactory>
    {
        private readonly GlmsApiFactory _factory;

        public AuthEndpointTests(GlmsApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Login_WithValidCredentials_Returns200AndToken()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync("/api/auth/login",
                new LoginRequestDto { Username = "admin", Password = "Admin@123" });

            response.IsSuccessStatusCode.Should().BeTrue();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
            body.Should().NotBeNull();
            body!.Token.Should().NotBeNullOrWhiteSpace();
            body.Username.Should().Be("admin");
            body.Role.Should().Be("Admin");
        }

        [Fact]
        public async Task Login_WithInvalidCredentials_Returns401()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync("/api/auth/login",
                new LoginRequestDto { Username = "admin", Password = "wrong" });

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ProtectedEndpoint_WithoutToken_Returns401()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/contracts");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
