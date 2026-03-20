using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Services
{
    public interface IUtilityMeterService
    {
        Task<List<UtilityMeter>> GetAllAsync();
        Task CreateAsync(UtilityMeter meter);
    }
}
