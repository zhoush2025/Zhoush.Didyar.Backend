using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addBasicDataTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicle_Person_PersonId",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "EventType",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "Key",
                schema: "Identity",
                table: "BasicData");

            migrationBuilder.EnsureSchema(
                name: "System");

            migrationBuilder.RenameTable(
                name: "BasicData",
                schema: "Identity",
                newName: "BasicData",
                newSchema: "System");

            migrationBuilder.RenameColumn(
                name: "Plaque",
                schema: "Core",
                table: "Vehicle",
                newName: "P4");

            migrationBuilder.RenameColumn(
                name: "PersonId",
                schema: "Core",
                table: "Vehicle",
                newName: "DriverId");

            migrationBuilder.RenameIndex(
                name: "IX_Vehicle_PersonId",
                schema: "Core",
                table: "Vehicle",
                newName: "IX_Vehicle_DriverId");

            migrationBuilder.AddColumn<string>(
                name: "P1",
                schema: "Core",
                table: "Vehicle",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "P2",
                schema: "Core",
                table: "Vehicle",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "P3",
                schema: "Core",
                table: "Vehicle",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "BasicDataTypeId",
                schema: "System",
                table: "BasicData",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "System",
                table: "BasicData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                schema: "System",
                table: "BasicData",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BasicDataType",
                schema: "System",
                columns: table => new
                {
                    BasicDataTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BasicDataType", x => x.BasicDataTypeId);
                });

            migrationBuilder.InsertData(
                schema: "System",
                table: "BasicDataType",
                columns: new[] { "BasicDataTypeId", "Code", "DeleteDateTime", "InsertDateTime", "IsDeleted", "Title", "UpdateDateTime" },
                values: new object[] { new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), "VehicleType", null, null, false, "نوع خودرو", null });

            migrationBuilder.InsertData(
                schema: "System",
                table: "BasicData",
                columns: new[] { "BasicDataId", "BasicDataTypeId", "Code", "CompanyId", "DeleteDateTime", "InsertDateTime", "IsDeleted", "Text", "UpdateDateTime" },
                values: new object[,]
                {
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0001"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "پراید", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0002"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "تیبا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0003"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "ساینا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0004"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "کوییک", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0005"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "پیکان", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0006"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "سمند", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0007"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "سورن", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0008"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "دنا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0009"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "رانا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0010"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "پژو 206", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0011"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "پژو 207", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0012"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "پژو 405", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0013"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "پژو پارس", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0014"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "تارا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0015"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "ال 90", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0016"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "ساندرو", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0017"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "مگان", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0018"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "ریو", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0019"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "سراتو", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0020"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "شاهین", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0021"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "اطلس", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0022"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "سهند", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0023"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "هایما", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0024"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "جک", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0025"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "کی ام سی", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0026"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "چری", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0027"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "فونیکس", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0028"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "ام وی ام", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0029"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "لاماری", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0030"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "فیدلیتی", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0031"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "دیگنیتی", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0032"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "ریسپکت", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0033"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "آریزو", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0034"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "تیگو", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0035"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "X22", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0036"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "X33", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0037"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "X55", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0038"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "تویوتا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0039"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "هیوندای", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0040"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "کیا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0041"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "نیسان", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0042"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "مزدا", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0043"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "سوزوکی", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0044"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "رنو", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0045"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "فولکس واگن", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0046"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "بنز", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0047"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "بی ام و", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0048"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "لکسوس", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0049"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "پورشه", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0050"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "ولوو", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0051"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "وانت", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0052"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "کامیون", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0053"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "کامیونت", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0054"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "اتوبوس", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0055"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "مینی بوس", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0056"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "کشنده", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0057"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "موتورسیکلت", null },
                    { new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0058"), new Guid("cda94398-8ff5-4173-8db0-aff80d919de5"), null, null, null, null, false, "تراکتور", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BasicData_BasicDataTypeId",
                schema: "System",
                table: "BasicData",
                column: "BasicDataTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_BasicData_BasicDataType_BasicDataTypeId",
                schema: "System",
                table: "BasicData",
                column: "BasicDataTypeId",
                principalSchema: "System",
                principalTable: "BasicDataType",
                principalColumn: "BasicDataTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicle_Person_DriverId",
                schema: "Core",
                table: "Vehicle",
                column: "DriverId",
                principalSchema: "Identity",
                principalTable: "Person",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BasicData_BasicDataType_BasicDataTypeId",
                schema: "System",
                table: "BasicData");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicle_Person_DriverId",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropTable(
                name: "BasicDataType",
                schema: "System");

            migrationBuilder.DropIndex(
                name: "IX_BasicData_BasicDataTypeId",
                schema: "System",
                table: "BasicData");

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0001"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0002"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0003"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0004"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0005"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0006"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0007"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0008"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0009"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0010"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0011"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0012"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0013"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0014"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0015"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0016"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0017"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0018"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0019"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0020"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0021"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0022"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0023"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0024"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0025"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0026"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0027"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0028"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0029"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0030"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0031"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0032"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0033"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0034"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0035"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0036"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0037"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0038"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0039"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0040"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0041"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0042"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0043"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0044"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0045"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0046"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0047"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0048"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0049"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0050"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0051"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0052"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0053"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0054"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0055"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0056"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0057"));

            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicData",
                keyColumn: "BasicDataId",
                keyValue: new Guid("a4e5d5a1-7d79-47f8-b9b2-0b6d2a6a0058"));

            migrationBuilder.DropColumn(
                name: "P1",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "P2",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "P3",
                schema: "Core",
                table: "Vehicle");

            migrationBuilder.DropColumn(
                name: "BasicDataTypeId",
                schema: "System",
                table: "BasicData");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "System",
                table: "BasicData");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                schema: "System",
                table: "BasicData");

            migrationBuilder.RenameTable(
                name: "BasicData",
                schema: "System",
                newName: "BasicData",
                newSchema: "Identity");

            migrationBuilder.RenameColumn(
                name: "P4",
                schema: "Core",
                table: "Vehicle",
                newName: "Plaque");

            migrationBuilder.RenameColumn(
                name: "DriverId",
                schema: "Core",
                table: "Vehicle",
                newName: "PersonId");

            migrationBuilder.RenameIndex(
                name: "IX_Vehicle_DriverId",
                schema: "Core",
                table: "Vehicle",
                newName: "IX_Vehicle_PersonId");

            migrationBuilder.AddColumn<int>(
                name: "EventType",
                schema: "Core",
                table: "Vehicle",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Key",
                schema: "Identity",
                table: "BasicData",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicle_Person_PersonId",
                schema: "Core",
                table: "Vehicle",
                column: "PersonId",
                principalSchema: "Identity",
                principalTable: "Person",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
