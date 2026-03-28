using ECommerceAPI.Models;
using ECommerceAPI.Repositories;

namespace ECommerceAPI.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;

        public ProductService(ProductRepository repo)
        {
            _repo = repo;
        }

        public List<Product> GetProducts()
        {
            return _repo.GetAll();
        }

        public void AddProduct(Product product)
        {
            _repo.Add(product);
            _repo.Save();
        }
    }
}
