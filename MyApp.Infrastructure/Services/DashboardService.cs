using MyApp.Domain.Enums;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Services
{
    public class DashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        // PHÒNG
        public int TotalRooms()
            => _context.Rooms.Count();

        public int RoomsByStatus(RoomStatus status)
            => _context.Rooms.Count(r => r.Status == status);

        // HỢP ĐỒNG
        public int ActiveContracts(ContractStatus status)
            => _context.Contracts.Count(c => c.Status == status);

        // DOANH THU
        public decimal MonthlyRevenue(int month, int year)
        {
            return _context.Invoices
                .Where(i => i.Paid && i.Month == month && i.Year == year)
                .Sum(i => (decimal?)i.Total) ?? 0;
        }

        // HÓA ĐƠN CHƯA THANH TOÁN
        public int UnpaidInvoices()
            => _context.Invoices.Count(i => !i.Paid);
    }
}
