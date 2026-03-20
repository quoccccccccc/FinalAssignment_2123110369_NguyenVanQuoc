using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Domain.Entities;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories
{
    public class UtilityMeterRepository
        : GenericRepository<UtilityMeter>, IUtilityMeterRepository
    {
        public UtilityMeterRepository(AppDbContext context) : base(context) { }
    }
}
