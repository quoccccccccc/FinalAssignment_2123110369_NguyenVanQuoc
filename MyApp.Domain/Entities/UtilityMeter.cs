using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.Entities
{
    public class UtilityMeter
    {
     
            public int Id { get; set; }

            public int RoomId { get; set; }
            public Room Room { get; set; } = null!;

            public int Month { get; set; }
            public int Year { get; set; }

            // Điện
            public int ElectricOld { get; set; }
            public int ElectricNew { get; set; }
            public decimal ElectricPrice { get; set; }

            // Nước 
            public int WaterOld { get; set; }
            public int WaterNew { get; set; }
            public decimal WaterPrice { get; set; }
    }
}
