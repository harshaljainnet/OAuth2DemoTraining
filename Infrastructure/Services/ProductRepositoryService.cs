using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OAuth2Demo.Infrastructure.Data;
using OAuth2Demo.Models;

namespace OAuth2Demo.Infrastructure.Services
{
    public class ProductRepositoryService : IProductRepositoryService
    {
        private readonly AzureTrainingDbContext _context;
        private readonly IMapper _mapper;

        public ProductRepositoryService(AzureTrainingDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            var entities = await _context.TblProducts.ToListAsync();
            return _mapper.Map<IEnumerable<Product>>(entities);
        }

        public async Task<Product> AddProduct(Product product)
        {
            var entity = _mapper.Map<TblProduct>(product);

            _context.TblProducts.Add(entity);
            await _context.SaveChangesAsync();

            // map back to domain (with generated ProductId)
            return _mapper.Map<Product>(entity);
        }
    }
}
