using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Services
{
    public interface ITenantService
    {
        Task<List<Tenant>> GetAllAsync();
        Task<Tenant?> GetByIdAsync(int id);
        Task CreateAsync(Tenant tenant);
        Task UpdateAsync(Tenant tenant);
        Task DeleteAsync(int id);
    }
}
