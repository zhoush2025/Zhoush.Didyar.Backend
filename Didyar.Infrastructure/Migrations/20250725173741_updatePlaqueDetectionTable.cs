using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatePlaqueDetectionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlaqueDetection_BasicData_DirectionId",
                schema: "Data",
                table: "PlaqueDetection");

            migrationBuilder.DropIndex(
                name: "IX_PlaqueDetection_DirectionId",
                schema: "Data",
                table: "PlaqueDetection");

            migrationBuilder.DropColumn(
                name: "DirectionId",
                schema: "Data",
                table: "PlaqueDetection");

            migrationBuilder.AddColumn<int>(
                name: "DirectionType",
                schema: "Data",
                table: "PlaqueDetection",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DirectionType",
                schema: "Data",
                table: "PlaqueDetection");

            migrationBuilder.AddColumn<Guid>(
                name: "DirectionId",
                schema: "Data",
                table: "PlaqueDetection",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PlaqueDetection_DirectionId",
                schema: "Data",
                table: "PlaqueDetection",
                column: "DirectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlaqueDetection_BasicData_DirectionId",
                schema: "Data",
                table: "PlaqueDetection",
                column: "DirectionId",
                principalSchema: "Identity",
                principalTable: "BasicData",
                principalColumn: "BasicDataId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
