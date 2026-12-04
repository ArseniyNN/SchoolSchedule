using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolSchedule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupIdToCurriculumItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "LessonSlots",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubGroupName",
                table: "LessonSlots",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "CurriculumItems",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubGroupName",
                table: "CurriculumItems",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "LessonSlots");

            migrationBuilder.DropColumn(
                name: "SubGroupName",
                table: "LessonSlots");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "CurriculumItems");

            migrationBuilder.DropColumn(
                name: "SubGroupName",
                table: "CurriculumItems");
        }
    }
}
