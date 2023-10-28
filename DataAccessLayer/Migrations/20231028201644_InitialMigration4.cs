using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                column: "Created",
                value: new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9369));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 22, 16, 43, 970, DateTimeKind.Local).AddTicks(9371), "DVD" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5918));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5922));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5924));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5928), null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5932), null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5934), null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5936));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Description" },
                values: new object[] { new DateTime(2023, 10, 28, 21, 8, 0, 653, DateTimeKind.Local).AddTicks(5938), null });
        }
    }
}
