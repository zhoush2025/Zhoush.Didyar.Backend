using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addAlertTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Event");

            migrationBuilder.CreateTable(
                name: "Alert",
                schema: "Event",
                columns: table => new
                {
                    AlertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alert", x => x.AlertId);
                });

            migrationBuilder.CreateTable(
                name: "AlertDetail",
                schema: "Event",
                columns: table => new
                {
                    AlertDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemType = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlertType = table.Column<int>(type: "int", nullable: false),
                    Threshold = table.Column<int>(type: "int", nullable: true),
                    ThrsholdOperator = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertDetail", x => x.AlertDetailId);
                    table.ForeignKey(
                        name: "FK_AlertDetail_Alert_AlertId",
                        column: x => x.AlertId,
                        principalSchema: "Event",
                        principalTable: "Alert",
                        principalColumn: "AlertId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlertNotificationType",
                schema: "Event",
                columns: table => new
                {
                    AlertNotificationTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NotificationType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertNotificationType", x => x.AlertNotificationTypeId);
                    table.ForeignKey(
                        name: "FK_AlertNotificationType_Alert_AlertId",
                        column: x => x.AlertId,
                        principalSchema: "Event",
                        principalTable: "Alert",
                        principalColumn: "AlertId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlertPerson",
                schema: "Event",
                columns: table => new
                {
                    AlertPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertPerson", x => x.AlertPersonId);
                    table.ForeignKey(
                        name: "FK_AlertPerson_Alert_AlertId",
                        column: x => x.AlertId,
                        principalSchema: "Event",
                        principalTable: "Alert",
                        principalColumn: "AlertId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlertPerson_Person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "Identity",
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlertSchedule",
                schema: "Event",
                columns: table => new
                {
                    AlertScheduleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    FromHour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToHour = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertSchedule", x => x.AlertScheduleId);
                    table.ForeignKey(
                        name: "FK_AlertSchedule_Alert_AlertId",
                        column: x => x.AlertId,
                        principalSchema: "Event",
                        principalTable: "Alert",
                        principalColumn: "AlertId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlertDetail_AlertId",
                schema: "Event",
                table: "AlertDetail",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertNotificationType_AlertId",
                schema: "Event",
                table: "AlertNotificationType",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertPerson_AlertId",
                schema: "Event",
                table: "AlertPerson",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertPerson_PersonId",
                schema: "Event",
                table: "AlertPerson",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertSchedule_AlertId",
                schema: "Event",
                table: "AlertSchedule",
                column: "AlertId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlertDetail",
                schema: "Event");

            migrationBuilder.DropTable(
                name: "AlertNotificationType",
                schema: "Event");

            migrationBuilder.DropTable(
                name: "AlertPerson",
                schema: "Event");

            migrationBuilder.DropTable(
                name: "AlertSchedule",
                schema: "Event");

            migrationBuilder.DropTable(
                name: "Alert",
                schema: "Event");
        }
    }
}
