using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public interface IClientApiService
    {
        Task<IReadOnlyList<ClientDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ClientDto> CreateAsync(CreateClientDto dto, CancellationToken cancellationToken = default);
    }
}
