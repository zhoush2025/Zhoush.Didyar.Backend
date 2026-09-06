using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addPlaqueModuleTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Module");

            migrationBuilder.EnsureSchema(
                name: "Data");

            migrationBuilder.CreateTable(
                name: "Plaque",
                schema: "Module",
                columns: table => new
                {
                    PlaqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CameraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CameraRegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InputDirectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OutputDirectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plaque", x => x.PlaqueId);
                    table.ForeignKey(
                        name: "FK_Plaque_BasicData_InputDirectionId",
                        column: x => x.InputDirectionId,
                        principalSchema: "Identity",
                        principalTable: "BasicData",
                        principalColumn: "BasicDataId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plaque_BasicData_OutputDirectionId",
                        column: x => x.OutputDirectionId,
                        principalSchema: "Identity",
                        principalTable: "BasicData",
                        principalColumn: "BasicDataId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plaque_CameraRegion_CameraRegionId",
                        column: x => x.CameraRegionId,
                        principalSchema: "Core",
                        principalTable: "CameraRegion",
                        principalColumn: "CameraRegionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plaque_Camera_CameraId",
                        column: x => x.CameraId,
                        principalSchema: "Core",
                        principalTable: "Camera",
                        principalColumn: "CameraId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlaqueDetection",
                schema: "Data",
                columns: table => new
                {
                    PlaqueDetectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CameraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DirectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    P1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    P2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    P3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    P4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlaqueText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleConfidence = table.Column<float>(type: "real", nullable: true),
                    VehicleType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Thumbnail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegisterDateTime = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaqueDetection", x => x.PlaqueDetectionId);
                    table.ForeignKey(
                        name: "FK_PlaqueDetection_BasicData_DirectionId",
                        column: x => x.DirectionId,
                        principalSchema: "Identity",
                        principalTable: "BasicData",
                        principalColumn: "BasicDataId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlaqueDetection_Camera_CameraId",
                        column: x => x.CameraId,
                        principalSchema: "Core",
                        principalTable: "Camera",
                        principalColumn: "CameraId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vehicle",
                schema: "Core",
                columns: table => new
                {
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Plaque = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EventTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicle", x => x.VehicleId);
                    table.ForeignKey(
                        name: "FK_Vehicle_BasicData_EventTypeId",
                        column: x => x.EventTypeId,
                        principalSchema: "Identity",
                        principalTable: "BasicData",
                        principalColumn: "BasicDataId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vehicle_Person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "Identity",
                        principalTable: "Person",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Plaque_CameraId",
                schema: "Module",
                table: "Plaque",
                column: "CameraId");

            migrationBuilder.CreateIndex(
                name: "IX_Plaque_CameraRegionId",
                schema: "Module",
                table: "Plaque",
                column: "CameraRegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Plaque_InputDirectionId",
                schema: "Module",
                table: "Plaque",
                column: "InputDirectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Plaque_OutputDirectionId",
                schema: "Module",
                table: "Plaque",
                column: "OutputDirectionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlaqueDetection_CameraId",
                schema: "Data",
                table: "PlaqueDetection",
                column: "CameraId");

            migrationBuilder.CreateIndex(
                name: "IX_PlaqueDetection_DirectionId",
                schema: "Data",
                table: "PlaqueDetection",
                column: "DirectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_EventTypeId",
                schema: "Core",
                table: "Vehicle",
                column: "EventTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicle_PersonId",
                schema: "Core",
                table: "Vehicle",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Plaque",
                schema: "Module");

            migrationBuilder.DropTable(
                name: "PlaqueDetection",
                schema: "Data");

            migrationBuilder.DropTable(
                name: "Vehicle",
                schema: "Core");
        }
    }
}
