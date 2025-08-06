using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Repositories;
using Services;
using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        var serviceProvider = services.BuildServiceProvider();

        using (var scope = serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.EnsureCreated();

            var productRepo = scope.ServiceProvider.GetRequiredService<IProductRepository>();
            var categoryRepo = scope.ServiceProvider.GetRequiredService<ICategoryRepository>();
            var orderRepo = scope.ServiceProvider.GetRequiredService<IOrderRepository>();


            var newCategory = new Category { Name = "Электроника", Description = "Гаджеты и устройства" };
            await categoryRepo.CreateAsync(newCategory);

            var newProduct = new Product
            {
                Name = "Смартфон",
                Description = "Флагманский смартфон",
                Price = 500m,
                CategoryId = newCategory.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            };
            await productRepo.CreateAsync(newProduct);

     
            var discountedPrice = DiscountService.ApplyDiscount(newProduct);
            Console.WriteLine($"Цена со скидкой: {discountedPrice}");

            var newOrder = new Order
            {
                CustomerName = "Иван Иванов",
                Address = "Москва, ул. Пушкина 10"
            };
            await orderRepo.CreateAsync(newOrder);

            await orderRepo.AddProductToOrderAsync(newOrder.Id, newProduct.Id);

   
            var orderFromDb = await orderRepo.GetByIdAsync(newOrder.Id);
            if (orderFromDb != null)
            {
                orderFromDb.Status = "Processing";
                await orderRepo.UpdateAsync(orderFromDb);
                Console.WriteLine($"Статус заказа: {orderFromDb.Status}");

                orderFromDb.Status = "Delivered";
                await orderRepo.UpdateAsync(orderFromDb);

  
                try
                {
                    orderFromDb.Status = "Processing";
                    await orderRepo.UpdateAsync(orderFromDb);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options => 
            options.UseInMemoryDatabase("TestDB"));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
    }
}