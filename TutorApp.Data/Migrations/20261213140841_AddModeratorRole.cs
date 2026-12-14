using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TutorApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddModeratorRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiplomaPath",
                table: "TeacherProfiles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiplomaPath",
                table: "TeacherProfiles",
                type: "text",
                nullable: true);
        }
    }
}
