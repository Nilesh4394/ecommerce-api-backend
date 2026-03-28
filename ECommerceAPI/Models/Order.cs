using System.Collections.Generic;
namespace ECommerceAPI.Models
{
    public class Order
    {
        public int Id { get; set; }   // Primary Key

        public int UserId { get; set; }  // Which user placed order

        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public List<OrderItem> Items { get; set; }
    }
}
