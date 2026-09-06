using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addGateAndObjectTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gate",
                schema: "Core",
                columns: table => new
                {
                    GateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Names = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gate", x => x.GateId);
                });

            migrationBuilder.CreateTable(
                name: "Object",
                schema: "Core",
                columns: table => new
                {
                    ObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WeightFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsEevent = table.Column<bool>(type: "bit", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Object", x => x.ObjectId);
                });

            migrationBuilder.CreateTable(
                name: "GateInputCameras",
                schema: "Core",
                columns: table => new
                {
                    InputCamerasCameraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InputGatesGateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GateInputCameras", x => new { x.InputCamerasCameraId, x.InputGatesGateId });
                    table.ForeignKey(
                        name: "FK_GateInputCameras_Camera_InputCamerasCameraId",
                        column: x => x.InputCamerasCameraId,
                        principalSchema: "Core",
                        principalTable: "Camera",
                        principalColumn: "CameraId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GateInputCameras_Gate_InputGatesGateId",
                        column: x => x.InputGatesGateId,
                        principalSchema: "Core",
                        principalTable: "Gate",
                        principalColumn: "GateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GateOutputCameras",
                schema: "Core",
                columns: table => new
                {
                    OutputCamerasCameraId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutputGatesGateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GateOutputCameras", x => new { x.OutputCamerasCameraId, x.OutputGatesGateId });
                    table.ForeignKey(
                        name: "FK_GateOutputCameras_Camera_OutputCamerasCameraId",
                        column: x => x.OutputCamerasCameraId,
                        principalSchema: "Core",
                        principalTable: "Camera",
                        principalColumn: "CameraId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GateOutputCameras_Gate_OutputGatesGateId",
                        column: x => x.OutputGatesGateId,
                        principalSchema: "Core",
                        principalTable: "Gate",
                        principalColumn: "GateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GateInputCameras_InputGatesGateId",
                schema: "Core",
                table: "GateInputCameras",
                column: "InputGatesGateId");

            migrationBuilder.CreateIndex(
                name: "IX_GateOutputCameras_OutputGatesGateId",
                schema: "Core",
                table: "GateOutputCameras",
                column: "OutputGatesGateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GateInputCameras",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "GateOutputCameras",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Object",
                schema: "Core");

            migrationBuilder.DropTable(
                name: "Gate",
                schema: "Core");
        }
    }
}
