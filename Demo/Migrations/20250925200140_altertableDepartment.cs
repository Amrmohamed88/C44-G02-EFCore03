using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class altertableDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseStudent");

            migrationBuilder.DropIndex(
                name: "IX_DepartmentId_DeptMangerId",
                table: "DepartmentId");

            migrationBuilder.AlterColumn<int>(
                name: "DeptMangerId",
                table: "DepartmentId",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "Stud_Crs",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stud_Crs", x => new { x.StudentId, x.CourseId });
                    table.ForeignKey(
                        name: "FK_Stud_Crs_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stud_Crs_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentId_DeptMangerId",
                table: "DepartmentId",
                column: "DeptMangerId",
                unique: true,
                filter: "[DeptMangerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Stud_Crs_CourseId",
                table: "Stud_Crs",
                column: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stud_Crs");

            migrationBuilder.DropIndex(
                name: "IX_DepartmentId_DeptMangerId",
                table: "DepartmentId");

            migrationBuilder.AlterColumn<int>(
                name: "DeptMangerId",
                table: "DepartmentId",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "CourseStudent",
                columns: table => new
                {
                    coursesCourseId = table.Column<int>(type: "int", nullable: false),
                    studentsStudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseStudent", x => new { x.coursesCourseId, x.studentsStudentId });
                    table.ForeignKey(
                        name: "FK_CourseStudent_Courses_coursesCourseId",
                        column: x => x.coursesCourseId,
                        principalTable: "Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseStudent_Students_studentsStudentId",
                        column: x => x.studentsStudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentId_DeptMangerId",
                table: "DepartmentId",
                column: "DeptMangerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseStudent_studentsStudentId",
                table: "CourseStudent",
                column: "studentsStudentId");
        }
    }
}
