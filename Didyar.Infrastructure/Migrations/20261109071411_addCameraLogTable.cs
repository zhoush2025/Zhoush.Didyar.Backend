using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addCameraLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CameraLog",
                schema: "Data",
                columns: table => new
                {
                    CameraLogId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CameraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CameraLog", x => x.CameraLogId);
                    table.ForeignKey(
                        name: "FK_CameraLog_Camera_CameraId",
                        column: x => x.CameraId,
                        principalSchema: "Core",
                        principalTable: "Camera",
                        principalColumn: "CameraId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CameraLog_CameraId",
                schema: "Data",
                table: "CameraLog",
                column: "CameraId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CameraLog",
                schema: "Data");
        }
    }
}
