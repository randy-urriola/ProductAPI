using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAPI.Migrations
{
    /// <inheritdoc />
    public partial class NewStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("2cc6641b-881c-4979-9ea2-1d2d9d9d9f1f"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("eeeb11b7-911a-4360-bcc0-8aec3c897c8b"));

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Users",
                newName: "UserName");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedByUserId", "CreationDate", "Description", "ModificationDate", "ModifiedByUserId", "Name", "Price", "State" },
                values: new object[,]
                {
                    { new Guid("b1f7f670-7b46-4182-9a79-b9191949b1f7"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 21, 1, 42, 39, 809, DateTimeKind.Utc).AddTicks(827), "Ultrabook de alto rendimiento", null, null, "Laptop Dell XPS", 1200.50m, true },
                    { new Guid("bcb35083-ef59-4bf9-a487-1c1955b6b9af"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 6, 21, 1, 42, 39, 809, DateTimeKind.Utc).AddTicks(831), "Mouse inalámbrico ergonómico", null, null, "Mouse Logitech", 35.99m, true }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "FechaCreacion",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "FechaCreacion",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("b1f7f670-7b46-4182-9a79-b9191949b1f7"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("bcb35083-ef59-4bf9-a487-1c1955b6b9af"));

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Users",
                newName: "Username");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedByUserId", "CreationDate", "Description", "ModificationDate", "ModifiedByUserId", "Name", "Price", "State" },
                values: new object[,]
                {
                    { new Guid("2cc6641b-881c-4979-9ea2-1d2d9d9d9f1f"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 6, 19, 23, 38, 23, 413, DateTimeKind.Utc).AddTicks(7625), "Mouse inalámbrico ergonómico", null, null, "Mouse Logitech", 35.99m, true },
                    { new Guid("eeeb11b7-911a-4360-bcc0-8aec3c897c8b"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 6, 19, 23, 38, 23, 413, DateTimeKind.Utc).AddTicks(7617), "Ultrabook de alto rendimiento", null, null, "Laptop Dell XPS", 1200.50m, true }
                });
        }
    }
}
