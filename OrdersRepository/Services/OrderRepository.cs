using Microsoft.EntityFrameworkCore;
using OrdersRepository.Data;
using OrdersRepository.Models;
using OrdersRepository.Services;
using OrdersRepository.ServicesInterfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersRepository.Services
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrdersRepositoryContext _dbCOntext;
        public OrderRepository(OrdersRepositoryContext dbContext)
        {
            _dbCOntext = _dbCOntext ?? throw new ArgumentNullException(nameof(dbContext));
        }
        public async Task<Order> CreateOrder(Order order)
        {
            _dbCOntext.Orders.Add(order);
            await _dbCOntext.SaveChangesAsync();
            return order;
        }

        public async Task<bool> DeleteOrderById(int OrderId)
        {
            var order = await _dbCOntext.Orders.FindAsync(OrderId);
            if (order == null)
            {
                return false;
            }
            _dbCOntext.Orders.Remove(order);
            await _dbCOntext.SaveChangesAsync();
            return true;

        }

        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            return await _dbCOntext.Orders.ToListAsync();
        }

        public async Task<Order> GetOrderById(int orderId)
        {
            return await _dbCOntext.Orders.FindAsync(orderId);
        }

        public async Task<bool> UpdateOrder(Order order)
        {
            var existingOrder = await _dbCOntext.Orders.FindAsync(order.Id);
            if (existingOrder == null)
                return false;
            existingOrder.Id = order.Id;
            await _dbCOntext.SaveChangesAsync();
            return true;
        }
    }
}
