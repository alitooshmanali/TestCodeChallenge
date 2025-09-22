using Domain.Exceptions;
using Domain.Properties;
using Domain.Services;

namespace Domain.Aggregates.Products
{
    public class Product : Entity, IAggregateRoot
    {
        private Product() 
        {
            Name = string.Empty;
            IsActive = true;
        }

        public long Code { get; private set; }

        public string Name { get; private set; }

        public decimal Price { get; private set; }

        public int Stock { get; private set; }

        public bool IsActive { get; private set; }

        public static Product Create
            (
            long code,
            string name,
            decimal price,
            int stock
            )
        {
            var product = new Product
            {
                Code = code,
                Name = name,
                Price = price,
                Stock = stock
            };


            // TODO: Add Audit Created
            // ...

            return product;
        }       

        public void DecreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException(DomainResources.Product_Quantity_MustBeGreaterThanZero, statusCodes.BadRequest);

            if (!IsActive)
                throw new DomainException(DomainResources.Product_IsNotActive, statusCodes.BadRequest);

            if (Stock == 0)
                throw new DomainException(DomainResources.Product_HasNoInventory, statusCodes.BadRequest);

            if (Stock - quantity < 0)
                throw new DomainException(DomainResources.Product_Stock_QuantityExceedsAvailableStock, statusCodes.BadRequest);

            Stock -= quantity;
        }
    }
}
