using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MultiDbApi.DataAccess.MySql.Migrations
{
    /// <inheritdoc />
    public partial class InitialMySqlMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    SKU = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507), "Electronic devices and accessories", true, "Electronics", new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507) },
                    { 2, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507), "Fashion and apparel", true, "Clothing", new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507) },
                    { 3, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507), "Books and publications", true, "Books", new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507) }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "IsActive", "Name", "Price", "SKU", "StockQuantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507), "High-performance laptop", true, "Laptop", 999.99m, "ELEC-001", 50, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507) },
                    { 2, 1, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507), "Latest model smartphone", true, "Smartphone", 699.99m, "ELEC-002", 100, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507) },
                    { 3, 2, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507), "Cotton t-shirt", true, "T-Shirt", 19.99m, "CLOTH-001", 200, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507) },
                    { 4, 3, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507), "Learn C# programming", true, "Programming Book", 49.99m, "BOOK-001", 30, new DateTime(2025, 9, 15, 7, 8, 17, 85, DateTimeKind.Utc).AddTicks(3507) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SKU",
                table: "Products",
                column: "SKU",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
