using Microsoft.EntityFrameworkCore;
using OrderFlow.Models;

namespace OrderFlow.Persistence;

public class DatabaseSeeder
{
    public async Task SeedAsync(OrderFlowContext db)
    {
        // якщо вже є дані — не сідаємо вдруге
        if (await db.Customers.AnyAsync())
            return;

        // =====================
        // PRODUCTS
        // =====================
        var products = new List<Product>
        {
            new() { Name = "Shure SM7B", Price = 1200, Category = "Audio", Stock = 5 },
            new() { Name = "Monitor 27", Price = 900, Category = "Electronics", Stock = 10 },
            new() { Name = "Keyboard", Price = 300, Category = "Electronics", Stock = 0 },
            new() { Name = "Cable XLR", Price = 50, Category = "Audio", Stock = 20 },
            new() { Name = "Desk", Price = 700, Category = "Furniture", Stock = 3 }
        };

        // =====================
        // CUSTOMERS
        // =====================
        var customers = new List<Customer>
        {
            new() { FullName = "Jan Kowalski", IsVip = true },
            new() { FullName = "Anna Nowak", IsVip = false },
            new() { FullName = "Piotr Zielinski", IsVip = false },
            new() { FullName = "Ola Wisniewska", IsVip = true }
        };

        await db.Products.AddRangeAsync(products);
        await db.Customers.AddRangeAsync(customers);
        await db.SaveChangesAsync();

        // беремо вже з БД (щоб були ID)
        var dbProducts = await db.Products.ToListAsync();
        var dbCustomers = await db.Customers.ToListAsync();

        // =====================
        // ORDERS (FIXED FK VERSION)
        // =====================
        var orders = new List<Order>
        {
            new()
            {
                CustomerId = dbCustomers[0].Id,
                Items = new List<OrderItem>
                {
                    new() { ProductId = dbProducts[0].Id, Quantity = 1 },
                    new() { ProductId = dbProducts[3].Id, Quantity = 2 }
                },
                Status = OrderStatus.New
            },
            new()
            {
                CustomerId = dbCustomers[1].Id,
                Items = new List<OrderItem>
                {
                    new() { ProductId = dbProducts[1].Id, Quantity = 1 }
                },
                Status = OrderStatus.New
            },
            new()
            {
                CustomerId = dbCustomers[2].Id,
                Items = new List<OrderItem>
                {
                    new() { ProductId = dbProducts[2].Id, Quantity = 2 }
                },
                Status = OrderStatus.New
            },
            new()
            {
                CustomerId = dbCustomers[3].Id,
                Items = new List<OrderItem>
                {
                    new() { ProductId = dbProducts[4].Id, Quantity = 1 }
                },
                Status = OrderStatus.Cancelled
            },
            new()
            {
                CustomerId = dbCustomers[0].Id,
                Items = new List<OrderItem>
                {
                    new() { ProductId = dbProducts[1].Id, Quantity = 1 }
                },
                Status = OrderStatus.New
            },
            new()
            {
                CustomerId = dbCustomers[1].Id,
                Items = new List<OrderItem>
                {
                    new() { ProductId = dbProducts[0].Id, Quantity = 1 }
                },
                Status = OrderStatus.Completed
            }
        };

        await db.Orders.AddRangeAsync(orders);
        await db.SaveChangesAsync();

        Console.WriteLine("✔ Database seeded successfully");
    }
}