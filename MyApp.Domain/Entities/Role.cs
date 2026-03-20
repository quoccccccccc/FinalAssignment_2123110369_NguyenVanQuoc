using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Domain.Enums.MyApp.Domain.Enums;

namespace MyApp.Domain.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public UserRole Name { get; set; }
    }
}
