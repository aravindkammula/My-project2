using OrdersRepository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersRepository.ServicesInterfaces
{
    public interface IProductsRepository
    {
        Task<IEnumerable<Product>> GetAllProducts();

        Task<Product> CreateProduct(Product product);
        Task<bool> UpdateProduct(Product product);
        Task<bool> DeleteProductById(int productId);
        Task<Product> GetProductById(int productId);
    }
}
