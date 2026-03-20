using MyApp.Domain.Entities;
using MyApp.Domain.Enums;
using MyApp.Application.Common;

namespace MyApp.Application.Interfaces.Services
{
    public interface IContractService
    {
        Task<PagedResult<Contract>> GetPagedAsync(
            int page,
            int pageSize,
            int? roomId = null,
            ContractStatus? status = null
        );

        Task<IEnumerable<Contract>> GetAllAsync(); // có thể giữ
        Task<Contract?> GetByIdAsync(int id);
        Task CreateAsync(Contract contract);
        Task UpdateAsync(Contract contract);
        Task EndContractAsync(int contractId);
    }

}
