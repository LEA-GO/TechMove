using TechMove.GLMS.Api.Repositories;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Services.Application
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var clients = await _clientRepository.GetAllAsync(cancellationToken);
            return clients.Select(MapToDto).ToList();
        }

        public async Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var client = await _clientRepository.GetByIdAsync(id, cancellationToken);
            return client == null ? null : MapToDto(client);
        }

        public async Task<ClientDto> CreateAsync(CreateClientDto dto, CancellationToken cancellationToken = default)
        {
            var entity = new Client
            {
                Name = dto.Name.Trim(),
                ContactDetails = dto.ContactDetails.Trim(),
                Region = dto.Region.Trim()
            };

            var saved = await _clientRepository.AddAsync(entity, cancellationToken);
            return MapToDto(saved);
        }

        private static ClientDto MapToDto(Client client) => new()
        {
            Id = client.Id,
            Name = client.Name,
            ContactDetails = client.ContactDetails,
            Region = client.Region
        };
    }
}
