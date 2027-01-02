using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HSoft.SurfllarSchool.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddClassPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "SurfClasses",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "SurfClasses");
        }
    }
}
