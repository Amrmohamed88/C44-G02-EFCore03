using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeAdressRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "address_City",
                table: "EmployessTable",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "address_Country",
                table: "EmployessTable",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "address_EmpId",
                table: "EmployessTable",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "address_Street",
                table: "EmployessTable",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeptMangerId",
                table: "DepartmentId",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentId_DeptMangerId",
                table: "DepartmentId",
                column: "DeptMangerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentId_EmployessTable_DeptMangerId",
                table: "DepartmentId",
                column: "DeptMangerId",
                principalTable: "EmployessTable",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentId_EmployessTable_DeptMangerId",
                table: "DepartmentId");

            migrationBuilder.DropIndex(
                name: "IX_DepartmentId_DeptMangerId",
                table: "DepartmentId");

            migrationBuilder.DropColumn(
                name: "address_City",
                table: "EmployessTable");

            migrationBuilder.DropColumn(
                name: "address_Country",
                table: "EmployessTable");

            migrationBuilder.DropColumn(
                name: "address_EmpId",
                table: "EmployessTable");

            migrationBuilder.DropColumn(
                name: "address_Street",
                table: "EmployessTable");

            migrationBuilder.DropColumn(
                name: "DeptMangerId",
                table: "DepartmentId");
        }
    }
}
