using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Services.Application
{
    public interface IClientService
    {
        Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ClientDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ClientDto> CreateAsync(CreateClientDto dto, CancellationToken cancellationToken = default);
    }
}
