using MyApp.Application.Interfaces.Services;
using MyApp.Application.Interfaces.UnitOfWork;
using MyApp.Domain.Entities;

namespace MyApp.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Triển khai hàm GetAllAsync để Interface không báo lỗi
        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            return await _unitOfWork.Invoices.GetAllAsync();
        }
        public async Task<IEnumerable<Invoice>> GetByPeriodAsync(int month, int year)
        {
            // Lấy tất cả danh sách từ Database
            var allInvoices = await _unitOfWork.Invoices.GetAllAsync();

            // Sử dụng LINQ để lọc theo Tháng và Năm ngay tại Service
            return allInvoices.Where(x => x.Month == month && x.Year == year).ToList();
        }
        public async Task CreateAsync(Invoice invoice)
        {
            invoice.Total = invoice.RoomFee + invoice.ElectricFee + invoice.WaterFee;

            // 1. Thêm vào Repository
            await _unitOfWork.Invoices.AddAsync(invoice);

            // 2. Gọi Save thông qua UnitOfWork để đảm bảo dùng đúng Context đang giữ đối tượng invoice
            await _unitOfWork.SaveChangesAsync();
            // Nếu UnitOfWork của bạn đặt tên là SaveChangesAsync thì dùng:
            // await _unitOfWork.SaveChangesAsync();
        }
    }
}