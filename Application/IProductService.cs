using OAuth2Demo.Models;

namespace OAuth2Demo.Application
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProducts();
        Task<Product> AddProduct(Product product);

    }
}
