using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFC_Assiginment03.Migrations
{
    /// <inheritdoc />
    public partial class Test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "topics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_topics_CourseId",
                table: "topics",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_topics_courses_CourseId",
                table: "topics",
                column: "CourseId",
                principalTable: "courses",
                principalColumn: "Course_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_topics_courses_CourseId",
                table: "topics");

            migrationBuilder.DropIndex(
                name: "IX_topics_CourseId",
                table: "topics");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "topics");
        }
    }
}
