using Domain.Services;

namespace Domain.Aggregates.Orders
{
    public class Order : Entity, IAggregateRoot
    {
        private Order()
        {
        }

        public static Order Create()
        {
            return new();
        }

    }
}
