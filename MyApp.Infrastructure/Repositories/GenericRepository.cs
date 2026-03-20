using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        // THÊM virtual để lớp con (ContractRepository) có thể override
        public virtual async Task<List<T>> GetAllAsync()
            => await _context.Set<T>().ToListAsync();

        // THÊM virtual để lớp con có thể override
        public virtual async Task<T?> GetByIdAsync(int id)
            => await _context.Set<T>().FindAsync(id);

        public async Task AddAsync(T entity)
            => await _context.Set<T>().AddAsync(entity);

        public void Update(T entity)
            => _context.Set<T>().Update(entity);

        public void Delete(T entity)
            => _context.Set<T>().Remove(entity);

        public IQueryable<T> Query(Expression<Func<T, bool>>? filter = null)
        {
            var query = _context.Set<T>().AsQueryable();
            return filter != null ? query.Where(filter) : query;
        }
    }
}