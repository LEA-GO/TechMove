using Microsoft.EntityFrameworkCore;
using TechMove.GLMS.Api.Data;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Shared.Enums;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private readonly AppDbContext _context;

        public ContractRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Contract>> GetAllAsync(ContractFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .AsQueryable();

            if (filter.Status.HasValue)
                query = query.Where(c => c.Status == filter.Status.Value);

            if (filter.StartFrom.HasValue)
                query = query.Where(c => c.StartDate >= filter.StartFrom.Value);

            if (filter.EndTo.HasValue)
                query = query.Where(c => c.EndDate <= filter.EndTo.Value);

            return await query
                .OrderByDescending(c => c.StartDate)
                .ToListAsync(cancellationToken);
        }

        public Task<Contract?> GetByIdAsync(int id, bool includeServiceRequests = false, CancellationToken cancellationToken = default)
        {
            IQueryable<Contract> query = _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client);

            if (includeServiceRequests)
                query = query.Include(c => c.ServiceRequests);

            return query.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<Contract> AddAsync(Contract contract, CancellationToken cancellationToken = default)
        {
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync(cancellationToken);

            return await _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .FirstAsync(c => c.Id == contract.Id, cancellationToken);
        }

        public async Task<Contract?> UpdateStatusAsync(int id, ContractStatus status, CancellationToken cancellationToken = default)
        {
            var contract = await _context.Contracts.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (contract == null) return null;

            contract.Status = status;
            await _context.SaveChangesAsync(cancellationToken);

            return await _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .FirstAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<Contract>> GetAvailableForRequestsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Contracts
                .AsNoTracking()
                .Include(c => c.Client)
                .Where(c => c.Status != ContractStatus.Expired && c.Status != ContractStatus.OnHold)
                .OrderBy(c => c.Id)
                .ToListAsync(cancellationToken);
        }
    }
}
