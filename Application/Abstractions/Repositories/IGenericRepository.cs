using System.Linq.Expressions;

namespace Application.Abstractions.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken );

        Task AddAsync(T entity, CancellationToken cancellationToken );
        void SetOriginalRowVersion(T entity, byte[] rowVersion);
        void Update(T entity);

        void Remove(T entity);

        Task<T?> GetFirstOrDefaultAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken );

        Task<List<T>> GetAllAsync(CancellationToken cancellationToken);

        Task<bool> AnyAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken, bool ignoreQueryFilters = false);
    }
}
