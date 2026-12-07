using Microsoft.EntityFrameworkCore;
using TechMove.GLMS.Api.Data;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _context;

        public ClientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Clients
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);
        }

        public Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<Client> AddAsync(Client client, CancellationToken cancellationToken = default)
        {
            _context.Clients.Add(client);
            await _context.SaveChangesAsync(cancellationToken);
            return client;
        }
    }
}
