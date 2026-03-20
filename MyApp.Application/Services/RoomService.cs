using MyApp.Application.Interfaces.Services;
using MyApp.Application.Interfaces.UnitOfWork;
using MyApp.Domain.Entities;
using MyApp.Domain.Enums;

namespace MyApp.Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoomService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Room>> GetAllAsync()
            => await _unitOfWork.Rooms.GetAllAsync();

        public async Task<Room?> GetByIdAsync(int id)
            => await _unitOfWork.Rooms.GetByIdAsync(id);

        public async Task CreateAsync(Room room)
        {
            room.Status = RoomStatus.Empty;
            await _unitOfWork.Rooms.AddAsync(room);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(Room room)
        {
            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room == null) return;

            _unitOfWork.Rooms.Delete(room);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
