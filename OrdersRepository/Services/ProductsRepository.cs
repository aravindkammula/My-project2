using Microsoft.EntityFrameworkCore;
using OrdersRepository.Data;
using OrdersRepository.Models;
using OrdersRepository.ServicesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersRepository.Services
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly OrdersRepositoryContext _dbContext;
        public ProductsRepository(OrdersRepositoryContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }
        public async Task<Product> CreateProduct(Product product)
        {
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProductById(int productId)
        {
            var product = await _dbContext.Products.FindAsync(productId);

            if (product == null)
            {
                return false;
            }
            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();

            return true;
        }


        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await _dbContext.Products.ToListAsync();
        }
        public async Task<Product?> GetProductById(int productId)
        {
            return await _dbContext.Products.FindAsync(productId);
        }


        public async Task<bool> UpdateProduct(Product product)
        {
            var existingProduct = await _dbContext.Products.FindAsync(product.Id);
            if (existingProduct == null)
                return false;
            existingProduct.Name = product.Name;
            await _dbContext.SaveChangesAsync();

            return true;

        }
    }
}

