using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitialM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Password = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<double>(type: "REAL", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    ManufacturerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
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
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalPrice = table.Column<double>(type: "REAL", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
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
                    CategoriesId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductsId = table.Column<int>(type: "INTEGER", nullable: false)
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
                name: "OrderProduct",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    Amount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderProduct", x => new { x.OrderId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_OrderProduct_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderProduct_Products_ProductId",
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
                    { 1, new DateTime(2020, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "1234", "Jozko Mrkva" },
                    { 2, new DateTime(2021, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "1234", "Ferko Baklažán" },
                    { 3, new DateTime(2022, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "1234", "Ignác Petržlen" },
                    { 4, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "1234", "Gabriel Paradajka" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Created", "TotalPrice", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1452), 2.0, 1 },
                    { 2, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1456), 199.0, 1 },
                    { 3, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1458), 123.0, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Created", "Description", "ManufacturerId", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1462), "Professional-grade Shure SM7B microphone for crystal-clear audio recording and broadcasting.", 1, "Shure SM7B Cardioid Dynamic Microphone", 399.0, 5 },
                    { 2, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1468), "Led Zeppelin: The Song Remains the Same\" concert DVD captures iconic performances.\r\n\r\n\r\n\r\n\r\n", 2, "Led Zeppelin: The Song Remains the Same (Concert DVD)", 14.99, 2 },
                    { 3, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1470), "YDP-144: Yamaha's digital piano offers authentic sound and realistic playing.", 3, "YDP-144 Digital Piano", 799.0, 3 },
                    { 4, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1472), "Sony WH-1000XM4 headphones excel with top-tier noise-cancellation and superior audio quality.", 4, "WH-1000XM4 Wireless Noise-Canceling Headphones", 349.99000000000001, 4 },
                    { 5, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1474), "The Beatles: Abbey Road legendary album showcases timeless musical brilliance.", 5, "The Beatles - Abbey Road", 24.989999999999998, 5 },
                    { 6, new DateTime(2023, 11, 19, 20, 13, 10, 451, DateTimeKind.Local).AddTicks(1477), "AC/DC: Live at Donington captures the iconic Australian rock band's electrifying performance.", 2, "AC/DC: Live at Donington", 24.989999999999998, 5 }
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
                table: "OrderProduct",
                columns: new[] { "OrderId", "ProductId", "Amount" },
                values: new object[,]
                {
                    { 1, 1, 5 },
                    { 1, 2, 2 },
                    { 2, 3, 3 },
                    { 3, 1, 5 },
                    { 3, 4, 1 },
                    { 3, 5, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoryProduct_ProductsId",
                table: "CategoryProduct",
                column: "ProductsId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProduct_ProductId",
                table: "OrderProduct",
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
                name: "OrderProduct");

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
