using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        IRoomRepository Rooms { get; }
        ITenantRepository Tenants { get; }
        IContractRepository Contracts { get; }
        IInvoiceRepository Invoices { get; }
        IUtilityMeterRepository UtilityMeters { get; }

        Task<int> SaveChangesAsync();
    }
}