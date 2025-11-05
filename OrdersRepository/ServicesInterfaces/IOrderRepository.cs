using OrdersRepository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersRepository.ServicesInterfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllOrders();

        Task<Order> CreateOrder(Order order);
        Task<bool> UpdateOrder(Order order);
        Task<bool> DeleteOrderById(int OrderId);
        Task<Order> GetOrderById(int orderId);
    }
}
