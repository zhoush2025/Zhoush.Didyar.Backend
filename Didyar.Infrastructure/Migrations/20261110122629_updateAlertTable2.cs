using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateAlertTable2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CameraLog_Camera_CameraId",
                schema: "Data",
                table: "CameraLog");

            migrationBuilder.AddColumn<Guid>(
                name: "AlertId",
                schema: "Data",
                table: "DetectionEvent",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CameraLog_Camera_CameraId",
                schema: "Data",
                table: "CameraLog",
                column: "CameraId",
                principalSchema: "Core",
                principalTable: "Camera",
                principalColumn: "CameraId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CameraLog_Camera_CameraId",
                schema: "Data",
                table: "CameraLog");

            migrationBuilder.DropColumn(
                name: "AlertId",
                schema: "Data",
                table: "DetectionEvent");

            migrationBuilder.AddForeignKey(
                name: "FK_CameraLog_Camera_CameraId",
                schema: "Data",
                table: "CameraLog",
                column: "CameraId",
                principalSchema: "Core",
                principalTable: "Camera",
                principalColumn: "CameraId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
