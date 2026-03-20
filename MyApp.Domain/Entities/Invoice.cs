using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.Entities
{
    public class Invoice
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract Contract { get; set; } = null!;

        public int Month { get; set; }
        public int Year { get; set; }

        public decimal RoomFee { get; set; }
        public decimal ElectricFee { get; set; }
        public decimal WaterFee { get; set; }

        public decimal Total { get; set; }
        public bool Paid { get; set; }
        public int UtilityMeterId { get; set; }
        public UtilityMeter UtilityMeter { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
