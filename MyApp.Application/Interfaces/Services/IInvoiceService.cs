using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Services
{
    public interface IInvoiceService
    {
        Task CreateAsync(Invoice invoice);
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<IEnumerable<Invoice>> GetByPeriodAsync(int month, int year);
    }
}
