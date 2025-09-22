using Domain.Services;
using Infrastructure.EFCores;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public abstract class ReadRepository<TEntity> : IReadRepository<TEntity>
        where TEntity : Entity
    {
        private readonly IMemoryCache _cache;
        private readonly string _cachePrefix;

        protected ReadRepository(IContext context, IMemoryCache cache)
        {
            Set = context.Set<TEntity>();
            _cache = cache;
            _cachePrefix = typeof(TEntity).Name;
        }

        protected DbSet<TEntity> Set { get; }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await Set.CountAsync(predicate, ct);
        }

        public async Task<int> CountAsync(CancellationToken ct)
        {
            return await Set.CountAsync(ct);
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken ct)
        {
            return await Set.AnyAsync(e => e.Id == id, ct);
        }

        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await Set.AnyAsync(predicate, ct);
        }

        public async Task<TEntity?> FindAsync(Guid id, CancellationToken ct)
        {
            return await Set.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
        }

        public async Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await Set.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<TEntity[]> FindsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await Set.AsNoTracking().Where(predicate).ToArrayAsync(ct);
        }

        public async Task<TEntity[]> FindsAsyncIQF(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await Set.IgnoreQueryFilters().Where(predicate).ToArrayAsync(ct);
        }

        public async Task<TEntity?> FindToUpdateAsync(Guid id, CancellationToken ct)
        {
            return await Set.FirstOrDefaultAsync(e => e.Id == id, ct);
        }

        public async Task<TEntity?> FindToUpdateAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await Set.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<TEntity?> FindToUpdateAsyncIQF(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
            return await Set.IgnoreQueryFilters().FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<List<TEntity>?> GetAllAsync(CancellationToken ct)
        {
            var cacheKey = $"{_cachePrefix}_all";
            if (_cache.TryGetValue(cacheKey, out List<TEntity>? entities))
                return entities;

            entities = await Set.AsNoTracking().ToListAsync(ct);
            _cache.Set(cacheKey, entities, TimeSpan.FromMinutes(2));
            return entities;
        }

        public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            var cacheKey = $"{_cachePrefix}_{id}";
            if (_cache.TryGetValue(cacheKey, out TEntity? entity))
                return entity;

            entity = await Set.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);
            if (entity != null)
            {
                _cache.Set(cacheKey, entity, TimeSpan.FromMinutes(5));
            }
            return entity;
        }
    }
}
