using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatePlaqueDetectionTable2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDateTime",
                schema: "Data",
                table: "PlaqueDetection",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InsertDateTime",
                schema: "Data",
                table: "PlaqueDetection",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "Data",
                table: "PlaqueDetection",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDateTime",
                schema: "Data",
                table: "PlaqueDetection",
                type: "datetime",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleteDateTime",
                schema: "Data",
                table: "PlaqueDetection");

            migrationBuilder.DropColumn(
                name: "InsertDateTime",
                schema: "Data",
                table: "PlaqueDetection");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "Data",
                table: "PlaqueDetection");

            migrationBuilder.DropColumn(
                name: "UpdateDateTime",
                schema: "Data",
                table: "PlaqueDetection");
        }
    }
}
