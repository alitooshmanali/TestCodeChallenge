using Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Services
{
    public abstract class BaseEntityTypeConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
        where TEntity : Entity
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.Property<byte[]>("RowVersion")
               .IsRowVersion()
               .IsConcurrencyToken();

            builder.Property<byte[]>("CreatedAt")
              .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}
