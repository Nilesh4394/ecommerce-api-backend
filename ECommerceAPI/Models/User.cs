using System.Text.Json.Serialization;

namespace ECommerceAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        [JsonIgnore]   // ✅ IMPORTANT FIX
        public ICollection<Order>? Orders { get; set; }
    }
}
