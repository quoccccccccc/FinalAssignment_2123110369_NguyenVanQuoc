using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Domain.Enums;

namespace MyApp.Domain.Entities
{
    public class Contract
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Deposit {get; set;}
        public ContractStatus Status { get; set; }
        public ICollection<ContractTenant> ContractTenants { get; set; }
    = new List<ContractTenant>();
        public ICollection<Invoice>? Invoices { get; set; }
        public string DisplayText => Room != null ? $"Phòng: {Room.RoomCode} (HĐ: {Id})" : $"Hợp đồng {Id}";

    }
}
