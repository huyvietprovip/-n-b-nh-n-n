using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace demo3.Migrations
{
    /// <inheritdoc />
    public partial class AddQrTokenToBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QrCodeToken",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QrCodeToken",
                table: "Bookings");
        }
    }
}
