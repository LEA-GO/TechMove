using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Services.Application
{
    public interface IServiceRequestService
    {
        Task<IReadOnlyList<ServiceRequestDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ServiceRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceRequestDto> CreateAsync(CreateServiceRequestDto dto, CancellationToken cancellationToken = default);
    }
}
