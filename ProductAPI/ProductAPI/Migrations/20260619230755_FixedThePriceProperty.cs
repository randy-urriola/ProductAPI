using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixedThePriceProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("637668ac-d983-41aa-bfe8-609353c990cd"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("a341df6d-7017-42c1-804a-57cd182d69d9"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("f261a6dd-b3ff-4df5-9966-da4010128059"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("fc1ea728-5478-4355-8680-691055502710"));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedByUser", "CreationDate", "Description", "ModificationDate", "ModifiedByUser", "Name", "Price", "State" },
                values: new object[,]
                {
                    { new Guid("126b766a-9974-4d75-9b70-d9ef90ed9628"), "admin", new DateTime(2026, 6, 19, 23, 7, 54, 646, DateTimeKind.Utc).AddTicks(5442), "Mouse inalámbrico ergonómico", null, null, "Mouse Logitech", 35.99m, true },
                    { new Guid("c07252e4-0471-4a4f-91fd-45ec0acb28cd"), "admin", new DateTime(2026, 6, 19, 23, 7, 54, 646, DateTimeKind.Utc).AddTicks(5438), "Ultrabook de alto rendimiento", null, null, "Laptop Dell XPS", 1200.50m, true }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "Username" },
                values: new object[,]
                {
                    { new Guid("223bf091-236b-4bd9-a46d-c2caf51a0542"), "tester@productapi.com", "test123", "tester" },
                    { new Guid("fc2ced78-83af-4c72-8004-463c75eb0aaa"), "admin@productapi.com", "admin123", "admin" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("126b766a-9974-4d75-9b70-d9ef90ed9628"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c07252e4-0471-4a4f-91fd-45ec0acb28cd"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("223bf091-236b-4bd9-a46d-c2caf51a0542"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("fc2ced78-83af-4c72-8004-463c75eb0aaa"));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedByUser", "CreationDate", "Description", "ModificationDate", "ModifiedByUser", "Name", "Price", "State" },
                values: new object[,]
                {
                    { new Guid("637668ac-d983-41aa-bfe8-609353c990cd"), "admin", new DateTime(2026, 6, 19, 23, 2, 22, 383, DateTimeKind.Utc).AddTicks(8980), "Ultrabook de alto rendimiento", null, null, "Laptop Dell XPS", 1200.50m, true },
                    { new Guid("a341df6d-7017-42c1-804a-57cd182d69d9"), "admin", new DateTime(2026, 6, 19, 23, 2, 22, 383, DateTimeKind.Utc).AddTicks(8986), "Mouse inalámbrico ergonómico", null, null, "Mouse Logitech", 35.99m, true }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "Username" },
                values: new object[,]
                {
                    { new Guid("f261a6dd-b3ff-4df5-9966-da4010128059"), "tester@productapi.com", "test123", "tester" },
                    { new Guid("fc1ea728-5478-4355-8680-691055502710"), "admin@productapi.com", "admin123", "admin" }
                });
        }
    }
}
