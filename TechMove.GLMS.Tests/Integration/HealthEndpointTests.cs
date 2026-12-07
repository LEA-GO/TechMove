using System.Net;
using FluentAssertions;

namespace TechMove.GLMS.Tests.Integration
{
    public class HealthEndpointTests : IClassFixture<GlmsApiFactory>
    {
        private readonly GlmsApiFactory _factory;

        public HealthEndpointTests(GlmsApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Health_Returns200AndPayload()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/health");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.Content.ReadAsStringAsync();
            body.Should().Contain("Healthy");
        }
    }
}
