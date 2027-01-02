using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HSoft.SurfllarSchool.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentLevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Level",
                table: "Students");
        }
    }
}
