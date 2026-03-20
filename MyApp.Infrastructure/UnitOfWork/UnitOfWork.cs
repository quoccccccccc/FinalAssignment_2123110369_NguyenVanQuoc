using MyApp.Application.Interfaces.Repositories;
using MyApp.Application.Interfaces.UnitOfWork;
using MyApp.Infrastructure.Data;
using MyApp.Infrastructure.Repositories;
namespace MyApp.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IRoomRepository Rooms { get; }
        public ITenantRepository Tenants { get; }
        public IContractRepository Contracts { get; }
        public IInvoiceRepository Invoices { get; }
        public IUtilityMeterRepository UtilityMeters { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Rooms = new RoomRepository(context);
            Tenants = new TenantRepository(context);
            Contracts = new ContractRepository(context);
            Invoices = new InvoiceRepository(context);
            UtilityMeters = new UtilityMeterRepository(context);
        }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
