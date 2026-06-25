using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAPI.Migrations
{
    /// <inheritdoc />
    public partial class MapeoFinal1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("5bdd1f59-cfc7-4761-ae31-a172607ea1e0"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("614269e8-b088-49c0-bc8d-9775943ffea6"));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedByUserId", "CreationDate", "Description", "ModificationDate", "ModifiedByUserId", "Name", "Price", "State" },
                values: new object[,]
                {
                    { new Guid("3b46ba2f-39fe-4baf-a1d7-049353751309"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTimeOffset(new DateTime(2026, 6, 24, 22, 57, 27, 858, DateTimeKind.Unspecified).AddTicks(1696), new TimeSpan(0, -5, 0, 0, 0)), "Ultrabook de alto rendimiento", null, null, "Laptop Dell XPS", 1200.50m, true },
                    { new Guid("67363b5c-e4e3-416c-b0e6-3c87483f57f7"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTimeOffset(new DateTime(2026, 6, 24, 22, 57, 27, 858, DateTimeKind.Unspecified).AddTicks(1699), new TimeSpan(0, -5, 0, 0, 0)), "Mouse inalámbrico ergonómico", null, null, "Mouse Logitech", 35.99m, true }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedDate", "PasswordHash" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 6, 24, 22, 57, 27, 858, DateTimeKind.Unspecified).AddTicks(1431), new TimeSpan(0, -5, 0, 0, 0)), "JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedDate", "PasswordHash" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 6, 24, 22, 57, 27, 858, DateTimeKind.Unspecified).AddTicks(1487), new TimeSpan(0, -5, 0, 0, 0)), "7NcYcNGWMxapfjrDQIyYNa2M8PPBvHA1J8MCZVNPda4=" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("3b46ba2f-39fe-4baf-a1d7-049353751309"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("67363b5c-e4e3-416c-b0e6-3c87483f57f7"));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedByUserId", "CreationDate", "Description", "ModificationDate", "ModifiedByUserId", "Name", "Price", "State" },
                values: new object[,]
                {
                    { new Guid("5bdd1f59-cfc7-4761-ae31-a172607ea1e0"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTimeOffset(new DateTime(2026, 6, 20, 21, 18, 13, 52, DateTimeKind.Unspecified).AddTicks(2803), new TimeSpan(0, -5, 0, 0, 0)), "Ultrabook de alto rendimiento", null, null, "Laptop Dell XPS", 1200.50m, true },
                    { new Guid("614269e8-b088-49c0-bc8d-9775943ffea6"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTimeOffset(new DateTime(2026, 6, 20, 21, 18, 13, 52, DateTimeKind.Unspecified).AddTicks(2808), new TimeSpan(0, -5, 0, 0, 0)), "Mouse inalámbrico ergonómico", null, null, "Mouse Logitech", 35.99m, true }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedDate", "PasswordHash" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 6, 20, 21, 18, 13, 52, DateTimeKind.Unspecified).AddTicks(2059), new TimeSpan(0, -5, 0, 0, 0)), "admin123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedDate", "PasswordHash" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 6, 20, 21, 18, 13, 52, DateTimeKind.Unspecified).AddTicks(2658), new TimeSpan(0, -5, 0, 0, 0)), "test123" });
        }
    }
}
