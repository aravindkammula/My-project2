using OrdersRepository.Data;
using OrdersRepository.Models;
using OrdersRepository.ServicesInterfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OrdersRepository.Services
{
        public class CustomerRepository : ICustomerRepository
        {
            private readonly OrdersRepositoryContext _dbContext;
            public CustomerRepository(OrdersRepositoryContext dbContext)
            {
                _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            }
            public async Task<Customer> CreateCustomer(Customer customer)
            {
                _dbContext.Customers.Add(customer);
                await _dbContext.SaveChangesAsync();
                return customer;
            }

            public async Task<bool> DeleteCustomerById(int customerId)
            {
                var customer = await _dbContext.Customers.FindAsync(customerId);

                if (customer == null)
                {
                    return false;
                }
                _dbContext.Customers.Remove(customer);
                await _dbContext.SaveChangesAsync();

                return true;
            }


            public async Task<IEnumerable<Customer>> GetAllCustomers()
            {
                return await _dbContext.Customers.ToListAsync();
            }

            public async Task<Customer?> GetCustomerById(int customerId)
            {
                return await _dbContext.Customers.FindAsync(customerId);
            }


            public async Task<bool> UpdateCustomer(Customer customer)
            {
                var existingProduct = await _dbContext.Products.FindAsync(customer.Id);
                if (existingProduct == null)
                    return false;
                existingProduct.Name = customer.FirstName;
                existingProduct.Name = customer.LastName;
            await _dbContext.SaveChangesAsync();

                return true;

            }
    }
}
