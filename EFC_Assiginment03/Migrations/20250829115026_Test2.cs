using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFC_Assiginment03.Migrations
{
    /// <inheritdoc />
    public partial class Test2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TopicId",
                table: "courses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_courses_TopicId",
                table: "courses",
                column: "TopicId");

            migrationBuilder.AddForeignKey(
                name: "FK_courses_topics_TopicId",
                table: "courses",
                column: "TopicId",
                principalTable: "topics",
                principalColumn: "TopicId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_courses_topics_TopicId",
                table: "courses");

            migrationBuilder.DropIndex(
                name: "IX_courses_TopicId",
                table: "courses");

            migrationBuilder.DropColumn(
                name: "TopicId",
                table: "courses");
        }
    }
}
