using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixedTableRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "CreatedByUser",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ModifiedByUser",
                table: "Products");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Products",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedByUserId",
                table: "Products",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "Username" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "admin@productapi.com", "admin123", "admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "tester@productapi.com", "test123", "tester" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedByUserId", "CreationDate", "Description", "ModificationDate", "ModifiedByUserId", "Name", "Price", "State" },
                values: new object[,]
                {
                    { new Guid("2cc6641b-881c-4979-9ea2-1d2d9d9d9f1f"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 6, 19, 23, 38, 23, 413, DateTimeKind.Utc).AddTicks(7625), "Mouse inalámbrico ergonómico", null, null, "Mouse Logitech", 35.99m, true },
                    { new Guid("eeeb11b7-911a-4360-bcc0-8aec3c897c8b"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 19, 23, 38, 23, 413, DateTimeKind.Utc).AddTicks(7617), "Ultrabook de alto rendimiento", null, null, "Laptop Dell XPS", 1200.50m, true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CreatedByUserId",
                table: "Products",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ModifiedByUserId",
                table: "Products",
                column: "ModifiedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Users_CreatedByUserId",
                table: "Products",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Users_ModifiedByUserId",
                table: "Products",
                column: "ModifiedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Users_CreatedByUserId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Users_ModifiedByUserId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CreatedByUserId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_ModifiedByUserId",
                table: "Products");

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("2cc6641b-881c-4979-9ea2-1d2d9d9d9f1f"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("eeeb11b7-911a-4360-bcc0-8aec3c897c8b"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ModifiedByUserId",
                table: "Products");

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUser",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByUser",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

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
    }
}
