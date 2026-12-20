using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Account.MicroService.Storage.Migrations
{
    /// <inheritdoc />
    public partial class migrateToDotNet10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("946e9393-6648-4d29-90dc-fb1c7f015336"),
                column: "ConcurrencyStamp",
                value: "b3011e24-d99e-43f4-9e8d-53143055c844");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("ec30935e-8025-4236-9b62-aaad87a2f326"),
                column: "ConcurrencyStamp",
                value: "33c0eb3b-d778-4b67-a821-49d1e7cc2b48");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("946e9393-6648-4d29-90dc-fb1c7f015336"),
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("ec30935e-8025-4236-9b62-aaad87a2f326"),
                column: "ConcurrencyStamp",
                value: null);
        }
    }
}
