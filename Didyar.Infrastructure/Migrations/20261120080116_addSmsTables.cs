using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addSmsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SmsTemplateId",
                schema: "Event",
                table: "Alert",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SmsSystemVariable",
                schema: "System",
                columns: table => new
                {
                    SmsSystemVariableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VariableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsSystemVariable", x => x.SmsSystemVariableId);
                });

            migrationBuilder.CreateTable(
                name: "SmsTemplate",
                schema: "System",
                columns: table => new
                {
                    SmsTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TemplateId = table.Column<long>(type: "bigint", nullable: false),
                    Website = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    MessageBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsTemplate", x => x.SmsTemplateId);
                });

            migrationBuilder.CreateTable(
                name: "SmsTemplateParameter",
                schema: "System",
                columns: table => new
                {
                    SmsTemplateParameterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SmsTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SmsSystemVariableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsTemplateParameter", x => x.SmsTemplateParameterId);
                    table.ForeignKey(
                        name: "FK_SmsTemplateParameter_SmsSystemVariable_SmsSystemVariableId",
                        column: x => x.SmsSystemVariableId,
                        principalSchema: "System",
                        principalTable: "SmsSystemVariable",
                        principalColumn: "SmsSystemVariableId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SmsTemplateParameter_SmsTemplate_SmsTemplateId",
                        column: x => x.SmsTemplateId,
                        principalSchema: "System",
                        principalTable: "SmsTemplate",
                        principalColumn: "SmsTemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "System",
                table: "SmsSystemVariable",
                columns: new[] { "SmsSystemVariableId", "Description", "DisplayName", "VariableName" },
                values: new object[,]
                {
                    { new Guid("a1000000-0000-0000-0000-000000000001"), "شماره پلاک شناسایی شده", "پلاک خودرو", "PLAQUE" },
                    { new Guid("a1000000-0000-0000-0000-000000000002"), "تاریخ وقوع رویداد", "تاریخ رویداد", "DATE" },
                    { new Guid("a1000000-0000-0000-0000-000000000003"), "زمان وقوع رویداد", "ساعت رویداد", "TIME" },
                    { new Guid("a1000000-0000-0000-0000-000000000004"), "نام دوربین ثبت کننده رویداد", "نام دوربین", "CAMERA" },
                    { new Guid("a1000000-0000-0000-0000-000000000005"), "نام درب یا ورودی", "نام درب", "GATE" },
                    { new Guid("a1000000-0000-0000-0000-000000000006"), "نام فرد شناسایی شده", "نام شخص", "PERSON" },
                    { new Guid("a1000000-0000-0000-0000-000000000007"), "نام شرکت مربوطه", "نام شرکت", "COMPANY" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alert_SmsTemplateId",
                schema: "Event",
                table: "Alert",
                column: "SmsTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsSystemVariable_VariableName",
                schema: "System",
                table: "SmsSystemVariable",
                column: "VariableName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SmsTemplateParameter_SmsSystemVariableId",
                schema: "System",
                table: "SmsTemplateParameter",
                column: "SmsSystemVariableId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsTemplateParameter_SmsTemplateId_SmsSystemVariableId",
                schema: "System",
                table: "SmsTemplateParameter",
                columns: new[] { "SmsTemplateId", "SmsSystemVariableId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Alert_SmsTemplate_SmsTemplateId",
                schema: "Event",
                table: "Alert",
                column: "SmsTemplateId",
                principalSchema: "System",
                principalTable: "SmsTemplate",
                principalColumn: "SmsTemplateId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alert_SmsTemplate_SmsTemplateId",
                schema: "Event",
                table: "Alert");

            migrationBuilder.DropTable(
                name: "SmsTemplateParameter",
                schema: "System");

            migrationBuilder.DropTable(
                name: "SmsSystemVariable",
                schema: "System");

            migrationBuilder.DropTable(
                name: "SmsTemplate",
                schema: "System");

            migrationBuilder.DropIndex(
                name: "IX_Alert_SmsTemplateId",
                schema: "Event",
                table: "Alert");

            migrationBuilder.DropColumn(
                name: "SmsTemplateId",
                schema: "Event",
                table: "Alert");
        }
    }
}
