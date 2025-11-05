using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrdersRepository.Services;
using OrdersRepository.ServicesInterfaces;
using ProductsWebApi.Models;

namespace ProductsWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<CustomerController> _logger;
        public CustomerController(ILogger<CustomerController> logger,
            ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        }
        [HttpPost(Name = "CreateCustomer")]
        public async Task<ActionResult<OrdersRepository.Models.Customer>> CreateCustomer(ProductsWebApi.Models.CustomerModel customer)
        {
            //TODO: Validations to make sure the product has enough information to create a product
            //TODO: convert the Webapi model to Repository model after validation
            var customerEntity = new OrdersRepository.Models.Customer()
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Phone = customer.Phone,
            };
            var createdcustomer = await _customerRepository.CreateCustomer(customerEntity);
            return createdcustomer;
        }



        //[HttpGet(Name = "ListProducts")]
        //public async Task<ActionResult<IEnumerable<Product>>> ListAllProducts()
        //{
        //    var products = await _productsRepository.GetAllProducts();
        //    return await Task.FromResult(products);
        //}

        [HttpGet("GetCustomersById")]
        public async Task<ActionResult<CustomerModel>> GetCustomersById(int id)
        {
            var customer = await _customerRepository.GetCustomerById(id);
            if (customer != null)
            {
                return new CustomerModel()
                {Id= customer.Id,
                    Address = customer.Address,
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    Phone = customer.Phone,
                };
            }
            else
                return NotFound($"Customer for {id} not found");

        }
    }
}
