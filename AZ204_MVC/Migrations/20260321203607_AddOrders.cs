using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AZ204_MVC.Migrations
{
    /// <inheritdoc />
    public partial class AddOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Customer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Course = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderDateUTC = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "Amount", "Course", "Customer", "Email", "OrderDateUTC" },
                values: new object[,]
                {
                    { 1, 99.99m, "Azure Fundamentals AZ-900", "John Doe", "john.doe@example.com", new DateTime(2026, 3, 15, 10, 30, 0, 0, DateTimeKind.Utc) },
                    { 2, 149.99m, "Azure Developer AZ-204", "Jane Smith", "jane.smith@example.com", new DateTime(2026, 3, 16, 14, 20, 0, 0, DateTimeKind.Utc) },
                    { 3, 129.99m, "Azure Administrator AZ-104", "Bob Johnson", "bob.johnson@example.com", new DateTime(2026, 3, 17, 9, 15, 0, 0, DateTimeKind.Utc) },
                    { 4, 199.99m, "Azure Solutions Architect AZ-305", "Alice Williams", "alice.williams@example.com", new DateTime(2026, 3, 18, 11, 45, 0, 0, DateTimeKind.Utc) },
                    { 5, 179.99m, "Azure Data Engineer DP-203", "Charlie Brown", "charlie.brown@example.com", new DateTime(2026, 3, 19, 16, 30, 0, 0, DateTimeKind.Utc) },
                    { 6, 159.99m, "Azure Security AZ-500", "Diana Prince", "diana.prince@example.com", new DateTime(2026, 3, 20, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, 189.99m, "Azure AI Engineer AI-102", "Ethan Hunt", "ethan.hunt@example.com", new DateTime(2026, 3, 20, 13, 20, 0, 0, DateTimeKind.Utc) },
                    { 8, 169.99m, "Azure DevOps AZ-400", "Fiona Green", "fiona.green@example.com", new DateTime(2026, 3, 21, 7, 45, 0, 0, DateTimeKind.Utc) },
                    { 9, 99.99m, "Azure Fundamentals AZ-900", "George Miller", "george.miller@example.com", new DateTime(2026, 3, 21, 10, 10, 0, 0, DateTimeKind.Utc) },
                    { 10, 139.99m, "Azure Database Administrator DP-300", "Helen Carter", "helen.carter@example.com", new DateTime(2026, 3, 21, 12, 30, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
