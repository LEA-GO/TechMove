using Microsoft.EntityFrameworkCore;
using TechMove.GLMS.Api.Data;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly AppDbContext _context;

        public ServiceRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ServiceRequest>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.Contract)
                .ThenInclude(c => c!.Client)
                .OrderByDescending(sr => sr.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<ServiceRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.Contract)
                .ThenInclude(c => c!.Client)
                .FirstOrDefaultAsync(sr => sr.Id == id, cancellationToken);
        }

        public async Task<ServiceRequest> AddAsync(ServiceRequest serviceRequest, CancellationToken cancellationToken = default)
        {
            _context.ServiceRequests.Add(serviceRequest);
            await _context.SaveChangesAsync(cancellationToken);

            return await _context.ServiceRequests
                .AsNoTracking()
                .Include(sr => sr.Contract)
                .ThenInclude(c => c!.Client)
                .FirstAsync(sr => sr.Id == serviceRequest.Id, cancellationToken);
        }
    }
}
