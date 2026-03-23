using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AZ204_MVC.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CustomerPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StockQty = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CostPrice", "CustomerPrice", "Description", "IsActive", "Name", "SKU", "StockQty" },
                values: new object[,]
                {
                    { 1, "Electronics", 800.00m, 1200.00m, "High-performance laptop for professionals", true, "Laptop", "LAP-001", 25 },
                    { 2, "Electronics", 15.00m, 29.99m, "Ergonomic wireless mouse with precision tracking", true, "Wireless Mouse", "MOU-001", 150 },
                    { 3, "Furniture", 120.00m, 249.99m, "Comfortable ergonomic office chair", true, "Office Chair", "CHR-001", 40 },
                    { 4, "Accessories", 5.00m, 12.99m, "2-meter USB-C charging cable", true, "USB-C Cable", "CAB-001", 300 },
                    { 5, "Electronics", 250.00m, 450.00m, "27-inch 4K UHD monitor", true, "Monitor 27\"", "MON-001", 30 },
                    { 6, "Electronics", 60.00m, 119.99m, "RGB mechanical keyboard with blue switches", true, "Mechanical Keyboard", "KEY-001", 80 },
                    { 7, "Furniture", 20.00m, 39.99m, "LED desk lamp with adjustable brightness", true, "Desk Lamp", "LMP-001", 60 },
                    { 8, "Electronics", 80.00m, 159.99m, "Noise-canceling Bluetooth headphones", true, "Wireless Headphones", "HDP-001", 45 },
                    { 9, "Electronics", 40.00m, 79.99m, "1080p HD webcam with built-in microphone", true, "Webcam HD", "WEB-001", 70 },
                    { 10, "Furniture", 200.00m, 399.99m, "Height-adjustable standing desk", true, "Standing Desk", "DSK-001", 20 },
                    { 11, "Accessories", 8.00m, 15.99m, "Adjustable smartphone holder", true, "Phone Stand", "PHN-001", 200 },
                    { 12, "Electronics", 70.00m, 129.99m, "Portable solid-state drive 1TB", true, "External SSD 1TB", "SSD-001", 55 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
