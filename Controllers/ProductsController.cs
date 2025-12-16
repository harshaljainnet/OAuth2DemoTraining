using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Graph.Models;
using OAuth2Demo.abstractions;
using OAuth2Demo.Application;
using OAuth2Demo.Dtos;
using OAuth2Demo.Models;
using System.Text.Json;

namespace OAuth2Demo.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _autoMapper;
        private readonly IDistributedCache _redisCache;
        private readonly ILogger<ProductsController> _logger;



        public ProductsController(IMapper mapper, IProductService productService, IDistributedCache redisCache, ILogger<ProductsController> logger)
        {
            _autoMapper = mapper;
            _productService = productService;
            _redisCache = redisCache;            
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IEnumerable<ProductResponseDto>> GetProducts()
        {
            // GetProducts API has been called
            _logger.LogError("This is actually not error.....");

            //// fetch from database if not found in cache
            //if(string.IsNullOrEmpty(await _redisCache.GetStringAsync("productsList")))
            //{
            //    var products = await _productService.GetAllProducts();  

            //    // set product list in cache
            //    byte[] productsListInBytes = JsonSerializer.SerializeToUtf8Bytes(products);
            //    await _redisCache.SetAsync("productsList", productsListInBytes);

            //    // return product list
            //    return _autoMapper.Map<IEnumerable<ProductResponseDto>>(products);
            //}

            //// else return from cache
            //else
            //{
            //    var obtainedByes = await _redisCache.GetAsync("productsList");
            //    var products = JsonSerializer.Deserialize<IEnumerable<Product>>(obtainedByes);
            //    return _autoMapper.Map<IEnumerable<ProductResponseDto>>(products);
            //}

            var products = await _productService.GetAllProducts();
            return _autoMapper.Map<IEnumerable<ProductResponseDto>>(products);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct([FromBody] ProductRequestDto productRequestDto)
        {
            // when a new product is added - simply delete record from cache
            //await _redisCache.RemoveAsync("productsList");

            var product = _autoMapper.Map<Product>(productRequestDto);

            var createdProduct = await _productService.AddProduct(product);

            var productResponseDto = _autoMapper.Map<ProductResponseDto>(createdProduct);

            return Ok(productResponseDto);
        }

        //[AllowAnonymous]
        //[HttpGet("users")]
        //// Here we read users from Azure AD
        //public async Task<IEnumerable<User>> GetAzureADUsers()
        //{
        //    // delegate this responsibility to user management service
        //    var users = await _userManagementService.GetTenantUsers();
        //    return users;
        //}
    }
}
