using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWeighing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "WeighingServerVersion",
                schema: "Tozin");

            migrationBuilder.CreateTable(
                name: "Weighing",
                schema: "Tozin",
                columns: table => new
                {
                    WeighingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PlateP1 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PlateP2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PlateP3 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PlateP4 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PlateKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DriverName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DriverPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VehicleTypeTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Serial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AmountToman = table.Column<long>(type: "bigint", nullable: false),
                    Payment = table.Column<int>(type: "int", nullable: false),
                    OperatorName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RegisterDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    ClientUpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    CompleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    ServerVersion = table.Column<long>(type: "bigint", nullable: false),
                    ModifiedByDeviceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReceivedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weighing", x => x.WeighingId);
                });

            migrationBuilder.CreateTable(
                name: "WeighingPass",
                schema: "Tozin",
                columns: table => new
                {
                    WeighingPassId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WeighingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    WeightKg = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    CargoTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CargoTypeText = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MeasuredDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    OperatorName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsManual = table.Column<bool>(type: "bit", nullable: false),
                    RawData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasImage = table.Column<bool>(type: "bit", nullable: false),
                    ImageAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeighingPass", x => x.WeighingPassId);
                    table.ForeignKey(
                        name: "FK_WeighingPass_Weighing_WeighingId",
                        column: x => x.WeighingId,
                        principalSchema: "Tozin",
                        principalTable: "Weighing",
                        principalColumn: "WeighingId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Weighing_CompanyId_PlateKey",
                schema: "Tozin",
                table: "Weighing",
                columns: new[] { "CompanyId", "PlateKey" });

            migrationBuilder.CreateIndex(
                name: "IX_Weighing_CompanyId_RegisterDateTime",
                schema: "Tozin",
                table: "Weighing",
                columns: new[] { "CompanyId", "RegisterDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Weighing_CompanyId_ServerVersion",
                schema: "Tozin",
                table: "Weighing",
                columns: new[] { "CompanyId", "ServerVersion" });

            migrationBuilder.CreateIndex(
                name: "IX_Weighing_CompanyId_Status",
                schema: "Tozin",
                table: "Weighing",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_WeighingPass_WeighingId_Sequence",
                schema: "Tozin",
                table: "WeighingPass",
                columns: new[] { "WeighingId", "Sequence" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WeighingPass",
                schema: "Tozin");

            migrationBuilder.DropTable(
                name: "Weighing",
                schema: "Tozin");

            migrationBuilder.DropSequence(
                name: "WeighingServerVersion",
                schema: "Tozin");
        }
    }
}
