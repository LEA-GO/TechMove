using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Services.Application
{
    public interface IContractService
    {
        Task<IReadOnlyList<ContractDto>> GetAllAsync(ContractFilterDto filter, CancellationToken cancellationToken = default);
        Task<ContractDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ContractDto> CreateAsync(CreateContractDto dto, CancellationToken cancellationToken = default);
        Task<ContractDto?> UpdateStatusAsync(int id, ContractStatusUpdateDto dto, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ContractDto>> GetAvailableForRequestsAsync(CancellationToken cancellationToken = default);
    }
}
