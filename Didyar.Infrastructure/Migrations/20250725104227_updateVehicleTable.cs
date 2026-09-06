using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateVehicleTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicle_BasicData_EventTypeId",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropIndex(
                name: "IX_Vehicle_EventTypeId",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "EventTypeId",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.AddColumn<int>(
                name: "EventType",
                schema: "Core",
                table: "Vehicle",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EventType",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.AddColumn<Guid>(
                name: "EventTypeId",
                schema: "Core",
                table: "Vehicle",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_EventTypeId",
                schema: "Core",
                table: "Vehicle",
                column: "EventTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicle_BasicData_EventTypeId",
                schema: "Core",
                table: "Vehicle",
                column: "EventTypeId",
                principalSchema: "Identity",
                principalTable: "BasicData",
                principalColumn: "BasicDataId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
