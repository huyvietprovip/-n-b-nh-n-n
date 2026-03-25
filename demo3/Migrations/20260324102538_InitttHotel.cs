using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace demo3.Migrations
{
    /// <inheritdoc />
    public partial class InitttHotel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FreeCancel",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PayAtHotel",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Hotels",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FreeCancel",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "PayAtHotel",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Hotels");
        }
    }
}
