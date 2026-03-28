namespace ECommerceAPI.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }   // Which order
        public int ProductId { get; set; } // Which product

        public int Quantity { get; set; }

        public Product Product { get; set; }

        // 🔥 ADD THIS
        public Order Order { get; set; }
    }
}
