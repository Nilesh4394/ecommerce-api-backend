using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Data;
using ECommerceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using ECommerceAPI.Services;
using Microsoft.EntityFrameworkCore;
using ECommerceAPI.DTOs;

namespace ECommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
       // private readonly AppDbContext _context;
        private readonly ProductService _service;
        public ProductController(ProductService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(_service.GetProducts());
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            _service.AddProduct(product);
            return Ok(product);
        }
        [HttpPost("upload")]
        public async Task<IActionResult> AddProductWithImage([FromForm] ProductUploadDto dto)
        {
            if (dto.Image == null)
                return BadRequest("Image required");

            var fileName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
            var filePath = Path.Combine("wwwroot/images", fileName);

            // ✅ IMPORTANT: create folder if not exists
            if (!Directory.Exists("wwwroot/images"))
            {
                Directory.CreateDirectory("wwwroot/images");
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.Image.CopyToAsync(stream);
            }

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                ImageUrl = "/images/" + fileName
            };

            _service.AddProduct(product);

            return Ok(product);
        }
    }
}
