using Domain.Aggregates.Orders;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Aggregates.Orders
{
    public class OrderLineConfigurations : BaseEntityTypeConfiguration<OrderLine>
    {
        public override void Configure(EntityTypeBuilder<OrderLine> builder)
        {
            builder.ToTable(nameof(OrderLine));
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.OrderId, x.ProductId });

            base.Configure(builder);
        }
    }
}
