using Microsoft.EntityFrameworkCore;
using OrdersRepository.Data;
using OrdersRepository.Services;
using OrdersRepository.ServicesInterfaces;
using ProductsWebApi.Middleware;
using Serilog;


var builder = WebApplication.CreateBuilder(args);
// Load configuration from appsettings.json
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File
    ("Logs/app-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 10, fileSizeLimitBytes: 10_000_000,
    rollOnFileSizeLimit: true).CreateLogger ();

IConfigurationRoot configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    //.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional:true, reloadOnChange: true)
    .Build();

// Add services to the container.
//builder.Services.AddDbContext<ProductWebApiContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<OrdersRepositoryContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Host.UseSerilog();

builder.Services.AddTransient<IProductsRepository, ProductsRepository>();
builder.Services.AddTransient<ICustomerRepository, CustomerRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
   
}

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseMvc();
//app.UseRouting();
app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();

