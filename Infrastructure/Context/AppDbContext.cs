using Infrastructure.EFCores;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Infrastructure.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IContext
    {
        public new async Task<bool> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct)
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct) >= 0;
        }


        public new async Task<bool> SaveChangesAsync(CancellationToken ct)
        {
            return await base.SaveChangesAsync(ct) >= 0;
        }


        public Task BeginTransaction(CancellationToken ct)
        {
            return Database.BeginTransactionAsync(ct);
        }


        public Task BeginTransaction(IsolationLevel isolationLevel, CancellationToken ct)
        {
            return Database.BeginTransactionAsync(isolationLevel, ct);
        }


        public async Task CommitTransaction(CancellationToken ct)
        {
            await Database.CommitTransactionAsync(ct);
            if (Database.CurrentTransaction is not null)
                await Database.CurrentTransaction.DisposeAsync();
        }


        public async Task RollbackTransaction(CancellationToken ct)
        {
            if (Database.CurrentTransaction is null)
                return;


            await Database.RollbackTransactionAsync(ct);
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BaseEntityTypeConfiguration<>).Assembly);


            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var foreignKeys = entityType.GetForeignKeys().ToList();
                if (foreignKeys.Count == 0)
                    continue;


                foreach (var foreignKey in foreignKeys)
                    foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
