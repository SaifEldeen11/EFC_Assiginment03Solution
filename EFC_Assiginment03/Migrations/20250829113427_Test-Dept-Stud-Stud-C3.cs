using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFC_Assiginment03.Migrations
{
    /// <inheritdoc />
    public partial class TestDeptStudStudC3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Course_Inst",
                newName: "course_Insts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "course_Insts",
                newName: "Course_Inst");
        }
    }
}
