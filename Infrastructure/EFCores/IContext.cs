using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EFCores
{
    public interface IContext : IDbContextSaveChange, IDbContextTransaction
    {
        DbSet<TEntity> Set<TEntity>() where TEntity : class;
    }
}
