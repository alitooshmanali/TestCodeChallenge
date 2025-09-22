using Domain.Services;
using Infrastructure.EFCores;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Caching.Memory;
using System.Linq.Expressions;

namespace Infrastructure.Repositories;

public abstract class Repository<TEntity> : IRepository<TEntity>
     where TEntity : Entity
{
    protected Repository(IContext context)
    {
        Set = context.Set<TEntity>();
    }

    protected DbSet<TEntity> Set { get; }

    public async Task AddAsync(TEntity entity, CancellationToken ct)
    {
        await Set.AddAsync(entity, ct);
    }


    public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct)
    {
        await Set.AddRangeAsync(entities, ct);
    }


    public void Update(TEntity entity)
    {
        Set.Update(entity);
    }


    public void UpdateRange(IEnumerable<TEntity> entities)
    {
        Set.UpdateRange(entities);
    }


    public async Task ExecuteUpdate
    (
        Expression<Func<SetPropertyCalls<TEntity>, SetPropertyCalls<TEntity>>> propertyCalls,
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken ct = default
    )
    {
        var set = predicate is null ? Set : Set.Where(predicate);
        await set.ExecuteUpdateAsync(propertyCalls, ct);
    }


    public async Task ExecuteDelete(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
    {
        await Set.Where(predicate).ExecuteDeleteAsync(ct);
    }


    public void Remove(TEntity entity)
    {
        Set.Remove(entity);
    }


    public void RemoveRange(TEntity[] entities)
    {
        foreach (var entity in entities)
            Remove(entity);
    }


    public void Delete(Guid id)
    {
        var entity = Set.Find(id);
        if (entity is null)
            throw new InvalidOperationException($"{typeof(TEntity).Name} not found for deletion");


        Delete(entity);
    }


    public void Delete(TEntity entity)
    {
        Set.Remove(entity);
    }
}
