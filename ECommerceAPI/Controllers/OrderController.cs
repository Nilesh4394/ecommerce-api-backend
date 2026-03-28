using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Data;
using ECommerceAPI.Models;
using ECommerceAPI.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }
        // Place Order
      
        [Authorize]
        [HttpPost]
        public IActionResult PlaceOrder([FromBody] CreateOrderRequest request)
        {
            // ✅ GET USER ID FROM TOKEN
            //  var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var userIdClaim = User.FindFirst("id");

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            var userId = int.Parse(userIdClaim.Value);

            var order = new Order
            {
                UserId = userId
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            order.TotalAmount = 0;

            foreach (var item in request.Items)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == item.ProductId);

                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    OrderId = order.Id
                };

                _context.OrderItems.Add(orderItem);

                order.TotalAmount += product.Price * item.Quantity;
            }
            _context.SaveChanges();

            return Ok("Order Placed Successfully");
        }

        // Get Orders
        [HttpGet]
        [Authorize]
        public IActionResult GetOrders()
        {
            var userId = int.Parse(User.FindFirst("id").Value);

            var orders = _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Select(o => new
                {
                    o.Id,
                    o.TotalAmount,
                    items = o.Items.Select(i => new
                    {
                        i.Id,
                        i.Quantity,
                        product = new
                        {
                            name = i.Product.Name,
                            price = i.Product.Price,
                            imageUrl = i.Product.ImageUrl
                        }
                    })
                })
                .ToList();

            return Ok(orders);
        }
    }
}
