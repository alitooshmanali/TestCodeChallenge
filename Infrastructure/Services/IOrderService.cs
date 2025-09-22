using Conteracts;
using Domain.Aggregates.Orders;

namespace Infrastructure.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CreateOrderDto dto, CancellationToken ct = default);
    }
}
