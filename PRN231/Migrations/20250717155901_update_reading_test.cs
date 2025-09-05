using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PRN231.Migrations
{
    /// <inheritdoc />
    public partial class update_reading_test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPremium",
                table: "Tests",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Readings",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsPremium",
                table: "Readings",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPremium",
                table: "Tests");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "IsPremium",
                table: "Readings");
        }
    }
}
