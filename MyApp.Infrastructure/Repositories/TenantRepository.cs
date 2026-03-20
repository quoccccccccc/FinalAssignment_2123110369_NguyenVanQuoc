using Microsoft.EntityFrameworkCore;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories
{
    public class TenantRepository : GenericRepository<Tenant>, ITenantRepository
    {
        public TenantRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Tenant?> GetByIdentifierAsync(string identifier)
        {
            return await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.CCCD == identifier);
        }

        public async Task<bool> IsIdentifierUniqueAsync(string identifier)
        {
            return !await _context.Tenants
                .AnyAsync(t => t.CCCD == identifier);
        }

        public async Task<(IEnumerable<Tenant> Items, int TotalCount)>
            GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Tenants.AsNoTracking();

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
