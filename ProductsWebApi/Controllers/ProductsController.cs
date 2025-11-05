using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrdersRepository.Models;
using OrdersRepository.Services;
using OrdersRepository.ServicesInterfaces;
using ProductsWebApi.Models;

namespace ProductsWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsRepository _productsRepository;
        private readonly ILogger<ProductsController> _logger;
        public ProductsController(ILogger<ProductsController> logger,
            IProductsRepository productsRepo)
        {
            _productsRepository = productsRepo ?? throw new ArgumentNullException(nameof(productsRepo));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        }
        [HttpPost(Name = "Create")]
        public async Task<ActionResult<OrdersRepository.Models.Product>> CreateProduct(ProductsWebApi.Models.ProductModel product)
        {
            //TODO: Validations to make sure the product has enough information to create a product
            //TODO: convert the Webapi model to Repository model after validation
            var productEntity = new OrdersRepository.Models.Product()
            {
                Id = product.Id,
                Name = product.Name,
               
                Price = product.Price,
            };
            var createdproduct = await _productsRepository.CreateProduct(productEntity);
            return createdproduct;
        }



        //[HttpGet(Name = "ListProducts")]
        //public async Task<ActionResult<IEnumerable<Product>>> ListAllProducts()
        //{
        //    var products = await _productsRepository.GetAllProducts();
        //    return await Task.FromResult(products);
        //}

        [HttpGet("GetProductById")]
        public async Task<ActionResult<ProductModel>> GetproductById(int id)
        {
            var product = await _productsRepository.GetProductById(id);
            if (product != null)
            {
                return new ProductModel()
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                };
            }
            else
                return NotFound($"Product for {id} not found");

        }
    }
}