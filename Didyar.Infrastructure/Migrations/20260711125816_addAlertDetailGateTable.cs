using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addAlertDetailGateTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlertDetailGate",
                schema: "Event",
                columns: table => new
                {
                    AlertDetailGateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlertDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertDetailGate", x => x.AlertDetailGateId);
                    table.ForeignKey(
                        name: "FK_AlertDetailGate_AlertDetail_AlertDetailId",
                        column: x => x.AlertDetailId,
                        principalSchema: "Event",
                        principalTable: "AlertDetail",
                        principalColumn: "AlertDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlertDetailGate_Gate_GateId",
                        column: x => x.GateId,
                        principalSchema: "Core",
                        principalTable: "Gate",
                        principalColumn: "GateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlertDetailGate_AlertDetailId",
                schema: "Event",
                table: "AlertDetailGate",
                column: "AlertDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertDetailGate_GateId",
                schema: "Event",
                table: "AlertDetailGate",
                column: "GateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlertDetailGate",
                schema: "Event");
        }
    }
}
