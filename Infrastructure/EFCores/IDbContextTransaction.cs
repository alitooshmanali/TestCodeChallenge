using System.Data;

namespace Infrastructure.EFCores
{
    public interface IDbContextTransaction
    {
        Task BeginTransaction(CancellationToken ct);
        Task BeginTransaction(IsolationLevel isolationLevel, CancellationToken ct);
        Task CommitTransaction(CancellationToken ct);
        Task RollbackTransaction(CancellationToken ct);

    }
}
