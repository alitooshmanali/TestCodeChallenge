namespace Infrastructure.EFCores
{
    public interface IDbContextSaveChange
    {
        Task<bool> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct);

        Task<bool> SaveChangesAsync(CancellationToken ct);
    }
}
