using Conteracts;
using Domain.Aggregates.Orders;
using Domain.Aggregates.Products;
using Domain.Exceptions;
using Infrastructure.EFCores;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.Implematations
{
    public class OrderService : IOrderService
    {
        private readonly IContext _db;

        private readonly IMemoryCache _cache;

        private const string ProductsCacheKey = "products_all";

        private const int MaxRetry = 3;

        public OrderService(IContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderDto dto, CancellationToken ct = default)
        {
            int attempt = 0;

            while (true)
            {
                attempt++;
                await _db.BeginTransaction(ct);

                try
                {
                    var order = Order.Create();

                    var productIds = dto.Lines.Select(l => l.ProductId).Distinct().ToList();
                    var products = await _db.Set<Product>()
                        .Where(p => productIds.Contains(p.Id))
                        .ToListAsync(ct);

                    if (products.Count != productIds.Count)
                        throw new DomainException("One or more products not found", statusCode.BadRequest);

                    var orderLines = new List<OrderLine>();
                    foreach (var line in dto.Lines)
                    {
                        var product = products.Single(p => p.Id == line.ProductId);
                        product.DecreaseStock(line.Quantity);
                        orderLines.Add(OrderLine.Create(order.Id, product.Id, line.Quantity));
                    }

                    await _db.Set<Order>().AddAsync(order, ct);
                    await _db.Set<OrderLine>().AddRangeAsync(orderLines, ct);

                    await _db.SaveChangesAsync(ct);
                    await _db.CommitTransaction(ct);

                    _cache.Remove(ProductsCacheKey);

                    return order;
                }
                catch (DbUpdateConcurrencyException)
                {
                    await _db.RollbackTransaction(ct);

                    if (attempt >= MaxRetry)
                        throw new DomainException("Concurrency conflict while creating order. Please retry.", statusCode.Conflict);

                    await Task.Delay(50 * attempt, ct);
                }
                catch
                {
                    await _db.RollbackTransaction(ct);
                    throw;
                }
            }
        }
    }
}
