using System.Text.Json.Serialization;

namespace ECommerceAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }

        [JsonIgnore]   // ✅ IMPORTANT FIX
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
