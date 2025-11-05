using Microsoft.EntityFrameworkCore;
using OrdersRepository.Models;

namespace OrdersRepository.Data
{
    public class OrdersRepositoryContext : DbContext
    {
        public OrdersRepositoryContext(DbContextOptions<OrdersRepositoryContext> options)
                : base(options)
        {

        }
        public DbSet<Customer> Customers { get; set; } = null;
        public DbSet<Product> Products { get; set; } = null;
        public DbSet<Order> Orders { get; set; } = null;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null;

    }
}
