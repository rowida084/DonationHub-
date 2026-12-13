using Application.Abstractions.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {

        private readonly AppDbContext _context;
        public GenericRepository(AppDbContext context)//constructor injection
        {
            _context = context;
        }
        public async Task AddAsync(T entity, CancellationToken ct)
        {
            await _context.Set<T>().AddAsync(entity, ct);
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _context.Set<T>()
                .FirstOrDefaultAsync(x => EF.Property<Guid>(x, "Id") == id, ct);
        }
        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
        public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<List<T>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Set<T>().ToListAsync(ct);
        }

        public async Task<bool> AnyAsync
            (Expression<Func<T, bool>> predicate, CancellationToken ct, bool ignoreQueryFilters = false)
        {

            IQueryable<T> query = _context.Set<T>();

            if (ignoreQueryFilters)
            {
                query = query.IgnoreQueryFilters();
            }

            return await query.AnyAsync(predicate, ct);
        }

        public void SetOriginalRowVersion(T entity, byte[] rowVersion)
        {
            _context.Entry(entity).Property("RowVersion")
                 .OriginalValue = rowVersion;
        }
    }
}
