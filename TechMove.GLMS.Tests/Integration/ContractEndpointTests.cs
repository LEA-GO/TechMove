using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Shared.Enums;

namespace TechMove.GLMS.Tests.Integration
{
    public class ContractEndpointTests : IClassFixture<GlmsApiFactory>
    {
        private readonly GlmsApiFactory _factory;

        public ContractEndpointTests(GlmsApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetContracts_ReturnsOkAndNonNullCollection()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

            var response = await client.GetAsync("/api/contracts");

            response.IsSuccessStatusCode.Should().BeTrue();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var contracts = await response.Content.ReadFromJsonAsync<List<ContractDto>>();
            contracts.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateContract_WithValidPayload_Returns201AndPersists()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

            
            var clientPayload = new CreateClientDto
            {
                Name = "Integration Test Client",
                ContactDetails = "ops@example.com",
                Region = "South Africa"
            };
            var clientResp = await client.PostAsJsonAsync("/api/clients", clientPayload);
            clientResp.StatusCode.Should().Be(HttpStatusCode.Created);
            var createdClient = await clientResp.Content.ReadFromJsonAsync<ClientDto>();

           
            var payload = new CreateContractDto
            {
                ClientId = createdClient!.Id,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddMonths(6),
                Status = ContractStatus.Active,
                ServiceLevel = "Gold"
            };
            var response = await client.PostAsJsonAsync("/api/contracts", payload);

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var created = await response.Content.ReadFromJsonAsync<ContractDto>();
            created.Should().NotBeNull();
            created!.Id.Should().BeGreaterThan(0);
            created.ClientName.Should().Be("Integration Test Client");
            created.Status.Should().Be(ContractStatus.Active);


            var getResponse = await client.GetAsync($"/api/contracts/{created.Id}");
            getResponse.IsSuccessStatusCode.Should().BeTrue();
            var fetched = await getResponse.Content.ReadFromJsonAsync<ContractDetailsDto>();
            fetched!.Id.Should().Be(created.Id);
        }

        [Fact]
        public async Task UpdateContractStatus_OnExistingContract_Returns200WithNewStatus()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

           
            var seededClient = await CreateClientAsync(client, "Status-Test Client");
            var contract = await CreateContractAsync(client, seededClient.Id, ContractStatus.Draft);


            var patchResponse = await client.PatchAsJsonAsync(
                $"/api/contracts/{contract.Id}/status",
                new ContractStatusUpdateDto { Status = ContractStatus.Active });

            patchResponse.IsSuccessStatusCode.Should().BeTrue();
            patchResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var updated = await patchResponse.Content.ReadFromJsonAsync<ContractDto>();
            updated!.Status.Should().Be(ContractStatus.Active);
        }

        [Fact]
        public async Task UpdateContractStatus_OnMissingContract_Returns404()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

            var response = await client.PatchAsJsonAsync(
                "/api/contracts/999999/status",
                new ContractStatusUpdateDto { Status = ContractStatus.Active });

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetContract_ById_WhenMissing_Returns404()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

            var response = await client.GetAsync("/api/contracts/123456");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetAvailableContracts_DoesNotIncludeExpiredOrOnHold()
        {
            var client = await AuthHelper.CreateAuthenticatedClientAsync(_factory);

            var seededClient = await CreateClientAsync(client, "Available-Filter Client");
            await CreateContractAsync(client, seededClient.Id, ContractStatus.Active);
            await CreateContractAsync(client, seededClient.Id, ContractStatus.Expired);
            await CreateContractAsync(client, seededClient.Id, ContractStatus.OnHold);

            var response = await client.GetAsync("/api/contracts/available");
            response.IsSuccessStatusCode.Should().BeTrue();

            var available = await response.Content.ReadFromJsonAsync<List<ContractDto>>();
            available.Should().NotBeNull();
            available!.Should().OnlyContain(c =>
                c.Status != ContractStatus.Expired && c.Status != ContractStatus.OnHold);
        }

        private static async Task<ClientDto> CreateClientAsync(HttpClient client, string name)
        {
            var resp = await client.PostAsJsonAsync("/api/clients", new CreateClientDto
            {
                Name = name,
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
