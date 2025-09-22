namespace Conteracts
{
    public class CreateOrderDto
    {
        public List<OrderLineDto> Lines { get; set; } = new();
    }
}
