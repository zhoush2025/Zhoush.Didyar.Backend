using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addVehicleDepratmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftSchedule_Shift_ShiftId",
                schema: "System",
                table: "ShiftSchedule");

            migrationBuilder.CreateTable(
                name: "DepartmentVehicle",
                schema: "System",
                columns: table => new
                {
                    DepartmentVehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentVehicle", x => x.DepartmentVehicleId);
                    table.ForeignKey(
                        name: "FK_DepartmentVehicle_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "System",
                        principalTable: "Department",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DepartmentVehicle_Vehicle_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "Core",
                        principalTable: "Vehicle",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentVehicle_DepartmentId",
                schema: "System",
                table: "DepartmentVehicle",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentVehicle_VehicleId",
                schema: "System",
                table: "DepartmentVehicle",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftSchedule_Shift_ShiftId",
                schema: "System",
                table: "ShiftSchedule",
                column: "ShiftId",
                principalSchema: "System",
                principalTable: "Shift",
                principalColumn: "ShiftId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftSchedule_Shift_ShiftId",
                schema: "System",
                table: "ShiftSchedule");

            migrationBuilder.DropTable(
                name: "DepartmentVehicle",
                schema: "System");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftSchedule_Shift_ShiftId",
                schema: "System",
                table: "ShiftSchedule",
                column: "ShiftId",
                principalSchema: "System",
                principalTable: "Shift",
                principalColumn: "ShiftId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
