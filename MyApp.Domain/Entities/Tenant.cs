using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.Entities
{
    public class Tenant
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string CCCD { get; set; } = null!;

        public ICollection<ContractTenant> ContractTenants { get; set; }
    = new List<ContractTenant>();
    }

}
