using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class Milestone1Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CategoryProduct",
                keyColumns: new[] { "CategoriesId", "ProductsId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "CategoryProduct",
                keyColumns: new[] { "CategoriesId", "ProductsId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "CategoryProduct",
                keyColumns: new[] { "CategoriesId", "ProductsId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.InsertData(
                table: "CategoryProduct",
                columns: new[] { "CategoriesId", "ProductsId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2906));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2913));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2916));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2921), "Professional-grade Shure SM7B microphone for crystal-clear audio recording and broadcasting." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2928), "Led Zeppelin: The Song Remains the Same\" concert DVD captures iconic performances.\r\n\r\n\r\n\r\n\r\n" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2932), "YDP-144: Yamaha's digital piano offers authentic sound and realistic playing." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2935), "Sony WH-1000XM4 headphones excel with top-tier noise-cancellation and superior audio quality." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2939), "The Beatles: Abbey Road legendary album showcases timeless musical brilliance." });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Created", "Description", "ManufacturerId", "Name", "Price", "Stock" },
                values: new object[] { 6, new DateTime(2023, 10, 29, 19, 40, 30, 485, DateTimeKind.Local).AddTicks(2944), "AC/DC: Live at Donington captures the iconic Australian rock band's electrifying performance.", 2, "AC/DC: Live at Donington", 24.989999999999998, 5 });

            migrationBuilder.InsertData(
                table: "CategoryProduct",
                columns: new[] { "CategoriesId", "ProductsId" },
                values: new object[] { 2, 6 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CategoryProduct",
                keyColumns: new[] { "CategoriesId", "ProductsId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "CategoryProduct",
                keyColumns: new[] { "CategoriesId", "ProductsId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.InsertData(
                table: "CategoryProduct",
                columns: new[] { "CategoriesId", "ProductsId" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 2, 1 },
                    { 3, 1 }
                });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9351));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9355));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9356));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9360), "Microphone" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9365), "DVD" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9367), "Piano" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9369), "Headphones which cancel noise." });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9371), "DVD" });
        }
    }
}
