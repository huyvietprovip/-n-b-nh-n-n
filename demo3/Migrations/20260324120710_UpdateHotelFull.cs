using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace demo3.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHotelFull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Hotels",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasAirConditioner",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasElevator",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasParking",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasReception24h",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasRestaurant",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "HasAirConditioner",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "HasElevator",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "HasParking",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "HasReception24h",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "HasRestaurant",
                table: "Hotels");
        }
    }
}
