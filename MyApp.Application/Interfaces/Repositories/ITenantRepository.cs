using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface ITenantRepository : IGenericRepository<Tenant>
    {
        Task<Tenant?> GetByIdentifierAsync(string identifier);

        Task<bool> IsIdentifierUniqueAsync(string identifier);

        Task<(IEnumerable<Tenant> Items, int TotalCount)>
            GetPagedAsync(int pageNumber, int pageSize);
    }
}
