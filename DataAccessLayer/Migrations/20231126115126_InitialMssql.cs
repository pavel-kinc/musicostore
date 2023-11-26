using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitialMssql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    ManufacturerId = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Manufacturers_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalTable: "Manufacturers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CategoryProduct",
                columns: table => new
                {
                    CategoriesId = table.Column<int>(type: "int", nullable: false),
                    ProductsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryProduct", x => new { x.CategoriesId, x.ProductsId });
                    table.ForeignKey(
                        name: "FK_CategoryProduct_Categories_CategoriesId",
                        column: x => x.CategoriesId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CategoryProduct_Products_ProductsId",
                        column: x => x.ProductsId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderProducts",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    ProductPrice = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderProducts", x => new { x.OrderId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_OrderProducts_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2018, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Microphone" },
                    { 2, new DateTime(2020, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "DVD" },
                    { 3, new DateTime(2014, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Instrument" },
                    { 4, new DateTime(2016, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Headphones" },
                    { 5, new DateTime(2021, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vinyl records" }
                });

            migrationBuilder.InsertData(
                table: "Manufacturers",
                columns: new[] { "Id", "Created", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2019, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shure" },
                    { 2, new DateTime(2011, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "DVD Master" },
                    { 3, new DateTime(2014, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Yamaha" },
                    { 4, new DateTime(2019, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sony" },
                    { 5, new DateTime(2022, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vinyl LP" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Password", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2020, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "1q2w3e4r", "Jozko Mrkva" },
                    { 2, new DateTime(2021, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "qux_KFQ!bdh7wma0hxj", "Ferko Baklažán" },
                    { 3, new DateTime(2022, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Summer2023", "Ignác Petržlen" },
                    { 4, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ironmaiden", "Gabriel Paradajka" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Created", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2540), 1 },
                    { 2, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2543), 1 },
                    { 3, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2545), 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Created", "Description", "IsPublished", "ManufacturerId", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2553), "Professional-grade Shure SM7B microphone for crystal-clear audio recording and broadcasting.", true, 1, "Shure SM7B Cardioid Dynamic Microphone", 399.0, 5 },
                    { 2, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2558), "Led Zeppelin: The Song Remains the Same\" concert DVD captures iconic performances.\r\n\r\n\r\n\r\n\r\n", true, 2, "Led Zeppelin: The Song Remains the Same (Concert DVD)", 14.99, 2 },
                    { 3, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2561), "YDP-144: Yamaha's digital piano offers authentic sound and realistic playing.", true, 3, "YDP-144 Digital Piano", 799.0, 3 },
                    { 4, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2563), "Sony WH-1000XM4 headphones excel with top-tier noise-cancellation and superior audio quality.", true, 4, "WH-1000XM4 Wireless Noise-Canceling Headphones", 349.99000000000001, 4 },
                    { 5, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2565), "The Beatles: Abbey Road legendary album showcases timeless musical brilliance.", true, 5, "The Beatles - Abbey Road", 24.989999999999998, 5 },
                    { 6, new DateTime(2023, 11, 26, 12, 51, 26, 837, DateTimeKind.Local).AddTicks(2568), "AC/DC: Live at Donington captures the iconic Australian rock band's electrifying performance.", false, 2, "AC/DC: Live at Donington", 24.989999999999998, 5 }
                });

            migrationBuilder.InsertData(
                table: "CategoryProduct",
                columns: new[] { "CategoriesId", "ProductsId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 2, 6 },
                    { 3, 3 },
                    { 4, 4 },
                    { 5, 5 }
                });

            migrationBuilder.InsertData(
                table: "OrderProducts",
                columns: new[] { "OrderId", "ProductId", "Amount", "ProductPrice" },
                values: new object[,]
                {
                    { 1, 1, 5, 399.0 },
                    { 1, 2, 2, 14.99 },
                    { 2, 3, 3, 799.0 },
                    { 3, 1, 5, 399.0 },
                    { 3, 4, 1, 349.99000000000001 },
                    { 3, 5, 2, 24.989999999999998 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoryProduct_ProductsId",
                table: "CategoryProduct",
                column: "ProductsId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_ProductId",
                table: "OrderProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ManufacturerId",
                table: "Products",
                column: "ManufacturerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategoryProduct");

            migrationBuilder.DropTable(
                name: "OrderProducts");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Manufacturers");
        }
    }
}
