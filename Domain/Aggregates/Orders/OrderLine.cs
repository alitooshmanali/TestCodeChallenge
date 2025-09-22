using Domain.Services;

namespace Domain.Aggregates.Orders
{
    public class OrderLine: Entity
    {
        private OrderLine() { }

        public Guid OrderId { get; private set; }

        public Guid ProductId { get; private set; }

        public int Quantity { get; private set; }

        public static OrderLine Create(Guid orderId, Guid productId, int quantity)
        {
            var orderLine = new OrderLine
            {
                OrderId = orderId,
                ProductId = productId,
                Quantity = quantity
            };

            return orderLine;
        }
    }
}
