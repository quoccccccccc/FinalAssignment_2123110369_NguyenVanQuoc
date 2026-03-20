using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.Entities
{
    public class ContractTenant
    {
        public int ContractId { get; set; }
        public Contract Contract { get; set; } = null!;

        public int TenantId { get; set; }
        public Tenant Tenant { get; set; } = null!;

        public bool IsRepresentative { get; set; }
    }
}