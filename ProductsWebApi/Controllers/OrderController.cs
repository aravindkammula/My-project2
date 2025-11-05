//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using OrdersRepository.Data;
//using OrdersRepository.Models;
//using OrdersRepository.Services;
//using OrdersRepository.ServicesInterfaces;
//using ProductsWebApi.Controllers;
//using ProductsWebApi.Models;


//namespace OrdersRepository.Controllers
//{
//    [ApiController]
//    [Route("[controller]")]
//    public class OrderController : ControllerBase
//    {
//        private readonly IOrderRepository _orderRepository;
//        private readonly ILogger<OrderController> _logger;
//        public OrderController(ILogger<OrderController> logger,
//           IOrderRepository orderRepository)
//        {
//            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));

//            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

//        }
//        [HttpPost(Name = "Create order")]
//        public async Task<ActionResult<OrdersRepository.Models.Order>> CreateOrder(ProductsWebApi.Models.OrderModel order)
//        {
//            //TODO: Validations to make sure the product has enough information to create a product
//            //TODO: convert the Webapi model to Repository model after validation
//            var orderEntity = new OrdersRepository.Models.Order()
//            {
//                Id = order.Id,
//                Name = order.Name,
//                Price = order.Price,
//            };
//            var createdorder = await _orderRepository.CreateOrder(orderEntity);
//            return createdorder;
//        }

//        [HttpGet("GetCustomersById")]
//        public async Task<ActionResult<CustomerModel>> GetCustomersById(int id)
//        {
//            var customer = await _customerRepository.GetCustomerById(id);
//            if (customer != null)
//            {
//                return new CustomerModel()
//                {
//                    Id = customer.Id,
//                    Address = customer.Address,
//                    FirstName = customer.FirstName,
//                    LastName = customer.LastName,
//                    Phone = customer.Phone,
//                };
//            }
//            else
//                return NotFound($"Customer for {id} not found");

//        }
//    }
//}
