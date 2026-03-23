using AZ204_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace AZ204_MVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
            
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Category = "Electronics",
                    Description = "High-performance laptop for professionals",
                    CostPrice = 800.00m,
                    CustomerPrice = 1200.00m,
                    SKU = "LAP-001",
                    StockQty = 25,
                    IsActive = true
                },
                new Product
                {
                    Id = 2,
                    Name = "Wireless Mouse",
                    Category = "Electronics",
                    Description = "Ergonomic wireless mouse with precision tracking",
                    CostPrice = 15.00m,
                    CustomerPrice = 29.99m,
                    SKU = "MOU-001",
                    StockQty = 150,
                    IsActive = true
                },
                new Product
                {
                    Id = 3,
                    Name = "Office Chair",
                    Category = "Furniture",
                    Description = "Comfortable ergonomic office chair",
                    CostPrice = 120.00m,
                    CustomerPrice = 249.99m,
                    SKU = "CHR-001",
                    StockQty = 40,
                    IsActive = true
                },
                new Product
                {
                    Id = 4,
                    Name = "USB-C Cable",
                    Category = "Accessories",
                    Description = "2-meter USB-C charging cable",
                    CostPrice = 5.00m,
                    CustomerPrice = 12.99m,
                    SKU = "CAB-001",
                    StockQty = 300,
                    IsActive = true
                },
                new Product
                {
                    Id = 5,
                    Name = "Monitor 27\"",
                    Category = "Electronics",
                    Description = "27-inch 4K UHD monitor",
                    CostPrice = 250.00m,
                    CustomerPrice = 450.00m,
                    SKU = "MON-001",
                    StockQty = 30,
                    IsActive = true
                },
                new Product
                {
                    Id = 6,
                    Name = "Mechanical Keyboard",
                    Category = "Electronics",
                    Description = "RGB mechanical keyboard with blue switches",
                    CostPrice = 60.00m,
                    CustomerPrice = 119.99m,
                    SKU = "KEY-001",
                    StockQty = 80,
                    IsActive = true
                },
                new Product
                {
                    Id = 7,
                    Name = "Desk Lamp",
                    Category = "Furniture",
                    Description = "LED desk lamp with adjustable brightness",
                    CostPrice = 20.00m,
                    CustomerPrice = 39.99m,
                    SKU = "LMP-001",
                    StockQty = 60,
                    IsActive = true
                },
                new Product
                {
                    Id = 8,
                    Name = "Wireless Headphones",
                    Category = "Electronics",
                    Description = "Noise-canceling Bluetooth headphones",
                    CostPrice = 80.00m,
                    CustomerPrice = 159.99m,
                    SKU = "HDP-001",
                    StockQty = 45,
                    IsActive = true
                },
                new Product
                {
                    Id = 9,
                    Name = "Webcam HD",
                    Category = "Electronics",
                    Description = "1080p HD webcam with built-in microphone",
                    CostPrice = 40.00m,
                    CustomerPrice = 79.99m,
                    SKU = "WEB-001",
                    StockQty = 70,
                    IsActive = true
                },
                new Product
                {
                    Id = 10,
                    Name = "Standing Desk",
                    Category = "Furniture",
                    Description = "Height-adjustable standing desk",
                    CostPrice = 200.00m,
                    CustomerPrice = 399.99m,
                    SKU = "DSK-001",
                    StockQty = 20,
                    IsActive = true
                },
                new Product
                {
                    Id = 11,
                    Name = "Phone Stand",
                    Category = "Accessories",
                    Description = "Adjustable smartphone holder",
                    CostPrice = 8.00m,
                    CustomerPrice = 15.99m,
                    SKU = "PHN-001",
                    StockQty = 200,
                    IsActive = true
                },
                new Product
                {
                    Id = 12,
                    Name = "External SSD 1TB",
                    Category = "Electronics",
                    Description = "Portable solid-state drive 1TB",
                    CostPrice = 70.00m,
                    CustomerPrice = 129.99m,
                    SKU = "SSD-001",
                    StockQty = 55,
                    IsActive = true
                }
            );

            // Seed Orders
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    OrderId = 1,
                    Customer = "John Doe",
                    Email = "john.doe@example.com",
                    Course = "Azure Fundamentals AZ-900",
                    Amount = 99.99m,
                    OrderDateUTC = new DateTime(2026, 3, 15, 10, 30, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 2,
                    Customer = "Jane Smith",
                    Email = "jane.smith@example.com",
                    Course = "Azure Developer AZ-204",
                    Amount = 149.99m,
                    OrderDateUTC = new DateTime(2026, 3, 16, 14, 20, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 3,
                    Customer = "Bob Johnson",
                    Email = "bob.johnson@example.com",
                    Course = "Azure Administrator AZ-104",
                    Amount = 129.99m,
                    OrderDateUTC = new DateTime(2026, 3, 17, 9, 15, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 4,
                    Customer = "Alice Williams",
                    Email = "alice.williams@example.com",
                    Course = "Azure Solutions Architect AZ-305",
                    Amount = 199.99m,
                    OrderDateUTC = new DateTime(2026, 3, 18, 11, 45, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 5,
                    Customer = "Charlie Brown",
                    Email = "charlie.brown@example.com",
                    Course = "Azure Data Engineer DP-203",
                    Amount = 179.99m,
                    OrderDateUTC = new DateTime(2026, 3, 19, 16, 30, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 6,
                    Customer = "Diana Prince",
                    Email = "diana.prince@example.com",
                    Course = "Azure Security AZ-500",
                    Amount = 159.99m,
                    OrderDateUTC = new DateTime(2026, 3, 20, 8, 0, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 7,
                    Customer = "Ethan Hunt",
                    Email = "ethan.hunt@example.com",
                    Course = "Azure AI Engineer AI-102",
                    Amount = 189.99m,
                    OrderDateUTC = new DateTime(2026, 3, 20, 13, 20, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 8,
                    Customer = "Fiona Green",
                    Email = "fiona.green@example.com",
                    Course = "Azure DevOps AZ-400",
                    Amount = 169.99m,
                    OrderDateUTC = new DateTime(2026, 3, 21, 7, 45, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 9,
                    Customer = "George Miller",
                    Email = "george.miller@example.com",
                    Course = "Azure Fundamentals AZ-900",
                    Amount = 99.99m,
                    OrderDateUTC = new DateTime(2026, 3, 21, 10, 10, 0, DateTimeKind.Utc)
                },
                new Order
                {
                    OrderId = 10,
                    Customer = "Helen Carter",
                    Email = "helen.carter@example.com",
                    Course = "Azure Database Administrator DP-300",
                    Amount = 139.99m,
                    OrderDateUTC = new DateTime(2026, 3, 21, 12, 30, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
