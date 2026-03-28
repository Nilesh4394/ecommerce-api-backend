using ECommerceAPI.Models;

namespace ECommerceAPI.DTOs
{
    public class CreateOrderRequest
    {
        public List<CreateOrderItemDto> Items { get; set; }
    }

    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
