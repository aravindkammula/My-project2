//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Design;
//using Microsoft.Extensions.Configuration;
//using System.IO;

//namespace ProductsWebApi.Data
//{
//    public class ProductWebApiContextFactory : IDesignTimeDbContextFactory<ProductWebApiContext>
//    {
//        public ProductWebApiContext CreateDbContext(string[] args)
//        {
//            // Load configuration from appsettings.json
//            IConfigurationRoot configuration = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json")
//                .Build();

//            // Read the connection string
//            var connectionString = configuration.GetConnectionString("DefaultConnection");

//            // Configure the context options
//            var optionsBuilder = new DbContextOptionsBuilder<ProductWebApiContext>();
//            optionsBuilder.UseSqlServer(connectionString);

//            return new ProductWebApiContext(optionsBuilder.Options);
//        }
//    }
//}
