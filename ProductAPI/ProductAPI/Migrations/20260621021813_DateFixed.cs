using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAPI.Migrations
{
    /// <inheritdoc />
    public partial class DateFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedDate",
                table: "Users",
                type: "datetimeoffset(3)",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "ModificationDate",
                table: "Products",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreationDate",
                table: "Products",
                type: "datetimeoffset(3)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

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
                column: "CreatedDate",
                value: new DateTimeOffset(new DateTime(2026, 6, 20, 21, 18, 13, 52, DateTimeKind.Unspecified).AddTicks(2059), new TimeSpan(0, -5, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "CreatedDate",
                value: new DateTimeOffset(new DateTime(2026, 6, 20, 21, 18, 13, 52, DateTimeKind.Unspecified).AddTicks(2658), new TimeSpan(0, -5, 0, 0, 0)));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("5bdd1f59-cfc7-4761-ae31-a172607ea1e0"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("614269e8-b088-49c0-bc8d-9775943ffea6"));

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Users");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<DateTime>(
                name: "ModificationDate",
                table: "Products",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreationDate",
                table: "Products",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset(3)");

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
    }
}
