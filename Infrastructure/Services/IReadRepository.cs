using Domain.Services;
using System.Linq.Expressions;

namespace Infrastructure.Services
{
    public interface IReadRepository<TEntity>
    {
        Task<bool> ExistsAsync(Guid id, CancellationToken ct);
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        Task<TEntity?> FindToUpdateAsync(Guid id, CancellationToken ct);
        Task<TEntity?> FindToUpdateAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        Task<TEntity?> FindToUpdateAsyncIQF(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        Task<TEntity[]> FindsAsyncIQF(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        Task<TEntity?> FindAsync(Guid id, CancellationToken ct);
        Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        Task<TEntity[]> FindsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        Task<int> CountAsync(CancellationToken ct);
        Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<TEntity>?> GetAllAsync(CancellationToken ct);
    }
}
