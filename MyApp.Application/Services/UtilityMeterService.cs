using MyApp.Application.Interfaces.Services;
using MyApp.Application.Interfaces.UnitOfWork;
using MyApp.Domain.Entities;

namespace MyApp.Application.Services
{
    public class UtilityMeterService : IUtilityMeterService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UtilityMeterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<UtilityMeter>> GetAllAsync()
            => await _unitOfWork.UtilityMeters.GetAllAsync();

        public async Task CreateAsync(UtilityMeter meter)
        {
            await _unitOfWork.UtilityMeters.AddAsync(meter);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
