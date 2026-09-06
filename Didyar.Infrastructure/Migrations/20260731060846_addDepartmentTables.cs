using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addDepartmentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Department",
                schema: "System",
                columns: table => new
                {
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManagerPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.DepartmentId);
                    table.ForeignKey(
                        name: "FK_Department_Person_ManagerPersonId",
                        column: x => x.ManagerPersonId,
                        principalSchema: "Identity",
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentGate",
                schema: "System",
                columns: table => new
                {
                    DepartmentGateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentGate", x => x.DepartmentGateId);
                    table.ForeignKey(
                        name: "FK_DepartmentGate_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "System",
                        principalTable: "Department",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DepartmentGate_Gate_GateId",
                        column: x => x.GateId,
                        principalSchema: "Core",
                        principalTable: "Gate",
                        principalColumn: "GateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentPerson",
                schema: "System",
                columns: table => new
                {
                    DepartmentPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentPerson", x => x.DepartmentPersonId);
                    table.ForeignKey(
                        name: "FK_DepartmentPerson_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "System",
                        principalTable: "Department",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DepartmentPerson_Person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "Identity",
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Department_ManagerPersonId",
                schema: "System",
                table: "Department",
                column: "ManagerPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentGate_DepartmentId",
                schema: "System",
                table: "DepartmentGate",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentGate_GateId",
                schema: "System",
                table: "DepartmentGate",
                column: "GateId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentPerson_DepartmentId",
                schema: "System",
                table: "DepartmentPerson",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentPerson_PersonId",
                schema: "System",
                table: "DepartmentPerson",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DepartmentGate",
                schema: "System");

            migrationBuilder.DropTable(
                name: "DepartmentPerson",
                schema: "System");

            migrationBuilder.DropTable(
                name: "Department",
                schema: "System");
        }
    }
}
