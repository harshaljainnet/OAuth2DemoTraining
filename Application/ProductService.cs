using OAuth2Demo.Infrastructure.Services;
using OAuth2Demo.Models;

namespace OAuth2Demo.Application
{
    public class ProductService : IProductService
    {
        private readonly IProductRepositoryService _repository;

        public ProductService(IProductRepositoryService repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await _repository.GetAllProducts();
        }

        public async Task<Product> AddProduct(Product product)
        {
            return await _repository.AddProduct(product);
        }
    }
}
