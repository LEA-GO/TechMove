using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Tests.Integration
{
    public class ServiceRequestEndpointTests : IClassFixture<GlmsApiFactory>
    {
        private readonly GlmsApiFactory _factory;

        public ServiceRequestEndpointTests(GlmsApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CreateServiceRequest_OnExpiredContract_Returns400()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

           
            var seededClient = await CreateClientAsync(client);
            var expiredContract = await CreateContractAsync(client, seededClient.Id, ContractStatus.Expired);

            var response = await client.PostAsJsonAsync("/api/service-requests", new CreateServiceRequestDto
            {
                ContractId = expiredContract.Id,
                Description = "Should not be allowed.",
                CostUsd = 100m
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateServiceRequest_WithMissingContract_Returns404()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

            var response = await client.PostAsJsonAsync("/api/service-requests", new CreateServiceRequestDto
            {
                ContractId = 99999,
                Description = "Should not be allowed.",
                CostUsd = 100m
            });

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetServiceRequests_ReturnsOk()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

            var response = await client.GetAsync("/api/service-requests");

            response.IsSuccessStatusCode.Should().BeTrue();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var requests = await response.Content.ReadFromJsonAsync<List<ServiceRequestDto>>();
            requests.Should().NotBeNull();
        }

        private static async Task<ClientDto> CreateClientAsync(HttpClient client)
        {
            var resp = await client.PostAsJsonAsync("/api/clients", new CreateClientDto
            {
                Name = "SR Test Client " + Guid.NewGuid(),
                ContactDetails = "test@example.com",
                Region = "Global"
            });
            resp.EnsureSuccessStatusCode();
            return (await resp.Content.ReadFromJsonAsync<ClientDto>())!;
        }

        private static async Task<ContractDto> CreateContractAsync(HttpClient client, int clientId, ContractStatus status)
        {
            var resp = await client.PostAsJsonAsync("/api/contracts", new CreateContractDto
            {
                ClientId = clientId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddMonths(3),
                Status = status,
                ServiceLevel = "Standard"
            });
            resp.EnsureSuccessStatusCode();
            return (await resp.Content.ReadFromJsonAsync<ContractDto>())!;
        }
    }
}
