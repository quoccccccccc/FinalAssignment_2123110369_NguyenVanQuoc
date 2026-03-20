using MyApp.Application.Common;
using MyApp.Application.Interfaces.Services;
using MyApp.Application.Interfaces.UnitOfWork;
using MyApp.Domain.Entities;
using MyApp.Domain.Enums;

namespace MyApp.Application.Services
{
    public class ContractService : IContractService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ContractService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Contract>> GetAllAsync()
        {
            return await _unitOfWork.Contracts.GetAllAsync();
        }

        public async Task<Contract?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Contracts.GetByIdAsync(id);
        }

        // ===== TẠO HỢP ĐỒNG =====
        public async Task CreateAsync(Contract contract)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(contract.RoomId)
                ?? throw new Exception("Phòng không tồn tại");

            if (room.Status == RoomStatus.Occupied)
                throw new Exception("Phòng đã có người thuê");

            contract.Status = ContractStatus.Active;
            room.Status = RoomStatus.Occupied;

            await _unitOfWork.Contracts.AddAsync(contract);
            _unitOfWork.Rooms.Update(room);

            await _unitOfWork.SaveChangesAsync();
        }

        // ===== SỬA HỢP ĐỒNG =====
        public async Task UpdateAsync(Contract contract)
        {
            var existing = await _unitOfWork.Contracts.GetByIdAsync(contract.Id)
                ?? throw new Exception("Hợp đồng không tồn tại");

            if (existing.Status == ContractStatus.Ended)
                throw new Exception("Hợp đồng đã kết thúc, không thể sửa");

            existing.StartDate = contract.StartDate;
            existing.EndDate = contract.EndDate;
            existing.Deposit = contract.Deposit;

            _unitOfWork.Contracts.Update(existing);
            await _unitOfWork.SaveChangesAsync();
        }

        // ===== KẾT THÚC HỢP ĐỒNG (THAY CHO XÓA) =====
        public async Task EndContractAsync(int contractId)
        {
            var contract = await _unitOfWork.Contracts.GetByIdAsync(contractId)
                ?? throw new Exception("Hợp đồng không tồn tại");

            if (contract.Status == ContractStatus.Ended)
                return;

            contract.Status = ContractStatus.Ended;

            // Trả phòng
            var room = await _unitOfWork.Rooms.GetByIdAsync(contract.RoomId);
            if (room != null)
            {
                room.Status = RoomStatus.Empty;
                _unitOfWork.Rooms.Update(room);
            }

            _unitOfWork.Contracts.Update(contract);
            await _unitOfWork.SaveChangesAsync();
        }

        public Task<PagedResult<Contract>> GetPagedAsync(int page, int pageSize, int? roomId = null, ContractStatus? status = null)
        {
            throw new NotImplementedException();
        }
    }
}
