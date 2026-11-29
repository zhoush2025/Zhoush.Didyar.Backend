using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addMaxImageUploadSizeInKBSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Identity",
                table: "Setting",
                columns: new[] { "SettingId", "CompanyId", "DeleteDateTime", "InsertDateTime", "IsDeleted", "Key", "UpdateDateTime", "Value" },
                values: new object[] { new Guid("7c3172f9-a8fa-4936-a780-ba6b2d3da62b"), null, null, new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "MaxImageUploadSizeInKB", null, "200" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Identity",
                table: "Setting",
                keyColumn: "SettingId",
                keyValue: new Guid("7c3172f9-a8fa-4936-a780-ba6b2d3da62b"));
        }
    }
}
