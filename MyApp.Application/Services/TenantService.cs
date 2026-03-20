using MyApp.Application.Interfaces.Services;
using MyApp.Application.Interfaces.UnitOfWork;
using MyApp.Domain.Entities;

namespace MyApp.Application.Services
{
    public class TenantService : ITenantService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TenantService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Tenant>> GetAllAsync()
            => await _unitOfWork.Tenants.GetAllAsync();

        public async Task<Tenant?> GetByIdAsync(int id)
            => await _unitOfWork.Tenants.GetByIdAsync(id);

        public async Task CreateAsync(Tenant tenant)
        {
            await _unitOfWork.Tenants.AddAsync(tenant);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(Tenant tenant)
        {
            _unitOfWork.Tenants.Update(tenant);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tenant = await _unitOfWork.Tenants.GetByIdAsync(id);
            if (tenant == null) return;

            _unitOfWork.Tenants.Delete(tenant);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
