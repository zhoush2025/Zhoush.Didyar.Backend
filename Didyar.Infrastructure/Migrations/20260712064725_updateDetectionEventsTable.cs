using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateDetectionEventsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlaqueDetectionEvent",
                schema: "Data");

            migrationBuilder.CreateTable(
                name: "DetectionEvent",
                schema: "Data",
                columns: table => new
                {
                    DetectionEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemType = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EventText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contacts = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlertTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetectionEvent", x => x.DetectionEventId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetectionEvent",
                schema: "Data");

            migrationBuilder.CreateTable(
                name: "PlaqueDetectionEvent",
                schema: "Data",
                columns: table => new
                {
                    PlaqueDetectionEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlaqueDetectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Contacts = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    EventText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaqueDetectionEvent", x => x.PlaqueDetectionEventId);
                    table.ForeignKey(
                        name: "FK_PlaqueDetectionEvent_PlaqueDetection_PlaqueDetectionId",
                        column: x => x.PlaqueDetectionId,
                        principalSchema: "Data",
                        principalTable: "PlaqueDetection",
                        principalColumn: "PlaqueDetectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlaqueDetectionEvent_PlaqueDetectionId",
                schema: "Data",
                table: "PlaqueDetectionEvent",
                column: "PlaqueDetectionId");
        }
    }
}
