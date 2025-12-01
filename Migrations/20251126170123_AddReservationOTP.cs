using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenGoBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationOTP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VerificationCode",
                table: "Reservations",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerificationCodeExpiry",
                table: "Reservations",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerificationCode",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "VerificationCodeExpiry",
                table: "Reservations");
        }
    }
}
