using Microsoft.EntityFrameworkCore;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories
{
    public class ContractRepository
        : GenericRepository<Contract>, IContractRepository
    {
        public ContractRepository(AppDbContext context) : base(context) { }

        public override async Task<List<Contract>> GetAllAsync()
        {
            return await _context.Contracts
                .Include(c => c.Room)
                .Include(c => c.ContractTenants!)
                    .ThenInclude(ct => ct.Tenant)
                .AsNoTracking()
                .ToListAsync();
        }

        public override async Task<Contract?> GetByIdAsync(int id)
        {
            return await _context.Contracts
                .Include(c => c.Room)
                .Include(c => c.ContractTenants!)
                    .ThenInclude(ct => ct.Tenant)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
