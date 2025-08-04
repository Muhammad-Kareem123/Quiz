using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exam_Api_v2.Migrations
{
    /// <inheritdoc />
    public partial class Y4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Subimtted",
                table: "Exams",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subimtted",
                table: "Exams");
        }
    }
}
