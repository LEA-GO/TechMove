using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Repositories
{
    public interface IServiceRequestRepository
    {
        Task<IReadOnlyList<ServiceRequest>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ServiceRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceRequest> AddAsync(ServiceRequest serviceRequest, CancellationToken cancellationToken = default);
    }
}
