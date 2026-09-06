using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateAlertDetailTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AlertDetail_Alert_AlertId",
                schema: "Event",
                table: "AlertDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertNotificationType_Alert_AlertId",
                schema: "Event",
                table: "AlertNotificationType");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertPerson_Alert_AlertId",
                schema: "Event",
                table: "AlertPerson");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertPerson_Person_PersonId",
                schema: "Event",
                table: "AlertPerson");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertSchedule_Alert_AlertId",
                schema: "Event",
                table: "AlertSchedule");

            migrationBuilder.DropColumn(
                name: "ThrsholdOperator",
                schema: "Event",
                table: "AlertDetail");

            migrationBuilder.AddColumn<int>(
                name: "ThresholdOperator",
                schema: "Event",
                table: "AlertDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertDetail_Alert_AlertId",
                schema: "Event",
                table: "AlertDetail",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertNotificationType_Alert_AlertId",
                schema: "Event",
                table: "AlertNotificationType",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertPerson_Alert_AlertId",
                schema: "Event",
                table: "AlertPerson",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertPerson_Person_PersonId",
                schema: "Event",
                table: "AlertPerson",
                column: "PersonId",
                principalSchema: "Identity",
                principalTable: "Person",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertSchedule_Alert_AlertId",
                schema: "Event",
                table: "AlertSchedule",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AlertDetail_Alert_AlertId",
                schema: "Event",
                table: "AlertDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertNotificationType_Alert_AlertId",
                schema: "Event",
                table: "AlertNotificationType");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertPerson_Alert_AlertId",
                schema: "Event",
                table: "AlertPerson");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertPerson_Person_PersonId",
                schema: "Event",
                table: "AlertPerson");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertSchedule_Alert_AlertId",
                schema: "Event",
                table: "AlertSchedule");

            migrationBuilder.DropColumn(
                name: "ThresholdOperator",
                schema: "Event",
                table: "AlertDetail");

            migrationBuilder.AddColumn<string>(
                name: "ThrsholdOperator",
                schema: "Event",
                table: "AlertDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertDetail_Alert_AlertId",
                schema: "Event",
                table: "AlertDetail",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertNotificationType_Alert_AlertId",
                schema: "Event",
                table: "AlertNotificationType",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertPerson_Alert_AlertId",
                schema: "Event",
                table: "AlertPerson",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertPerson_Person_PersonId",
                schema: "Event",
                table: "AlertPerson",
                column: "PersonId",
                principalSchema: "Identity",
                principalTable: "Person",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertSchedule_Alert_AlertId",
                schema: "Event",
                table: "AlertSchedule",
                column: "AlertId",
                principalSchema: "Event",
                principalTable: "Alert",
                principalColumn: "AlertId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
