using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class alterdept : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DepartmentId",
                columns: new[] { "DeptID", "Dateifceation", "Departmentname", "DeptMangerId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "IT", null },
                    { 2, new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "HR", null },
                    { 3, new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Payroll", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DepartmentId",
                keyColumn: "DeptID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DepartmentId",
                keyColumn: "DeptID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DepartmentId",
                keyColumn: "DeptID",
                keyValue: 3);
        }
    }
}
