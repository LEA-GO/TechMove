using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Shared.Enums;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Repositories
{
    public interface IContractRepository
    {
        Task<IReadOnlyList<Contract>> GetAllAsync(ContractFilterDto filter, CancellationToken cancellationToken = default);
        Task<Contract?> GetByIdAsync(int id, bool includeServiceRequests = false, CancellationToken cancellationToken = default);
        Task<Contract> AddAsync(Contract contract, CancellationToken cancellationToken = default);
        Task<Contract?> UpdateStatusAsync(int id, ContractStatus status, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Contract>> GetAvailableForRequestsAsync(CancellationToken cancellationToken = default);
    }
}
