using Microsoft.EntityFrameworkCore;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories
{
    public class RoomRepository : GenericRepository<Room>, IRoomRepository
    {
        public RoomRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Room?> GetByRoomCodeAsync(string roomCode)
        {
            return await _context.Rooms
                .FirstOrDefaultAsync(r => r.RoomCode == roomCode);
        }
    }
}
