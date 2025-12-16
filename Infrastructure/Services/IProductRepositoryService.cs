using OAuth2Demo.Models;

namespace OAuth2Demo.Infrastructure.Services
{
    public interface IProductRepositoryService
    {
        Task<IEnumerable<Product>> GetAllProducts();
        Task<Product> AddProduct(Product product);
    }
}
