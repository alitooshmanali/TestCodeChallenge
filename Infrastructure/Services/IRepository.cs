using Domain.Services;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Infrastructure.Services
{
    public interface IRepository<TEntity> where TEntity : Entity
    {
        Task AddAsync(TEntity entity, CancellationToken ct);
        Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct);
        void Update(TEntity entity);
        void UpdateRange(IEnumerable<TEntity> entities);


        Task ExecuteUpdate
        (
            Expression<Func<SetPropertyCalls<TEntity>, SetPropertyCalls<TEntity>>> propertyCalls,
            Expression<Func<TEntity, bool>>? predicate,
            CancellationToken ct = default
        );


        Task ExecuteDelete(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);


        void Remove(TEntity entity);
        void RemoveRange(TEntity[] entities);
        void Delete(Guid id);
        void Delete(TEntity entity);

    }
}
