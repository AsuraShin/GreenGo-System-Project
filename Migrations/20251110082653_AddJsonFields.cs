using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenGoBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddJsonFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                table: "Destinations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "Destinations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleMapsEmbedUrl",
                table: "Destinations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Highlights",
                table: "Destinations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HoursDaily",
                table: "Destinations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HoursNotice",
                table: "Destinations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncludedServices",
                table: "Destinations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PriceLabel",
                table: "Destinations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactEmail",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "GoogleMapsEmbedUrl",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "Highlights",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "HoursDaily",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "HoursNotice",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "IncludedServices",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "PriceLabel",
                table: "Destinations");
        }
    }
}
