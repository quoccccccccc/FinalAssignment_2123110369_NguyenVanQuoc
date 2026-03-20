using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Domain.Enums;

namespace MyApp.Domain.Entities
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomCode { get; set; } = null!;
        public decimal Price { get; set; }
        public RoomStatus Status { get; set; }
        public ICollection<Contract>?Contracts { get; set; }
        public ICollection<UtilityMeter>? UtilityMeters { get; set; }

        public override string ToString()
        {
            return RoomCode;
        }

    }
}
