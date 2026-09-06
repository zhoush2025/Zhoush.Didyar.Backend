using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addDepartmentSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDateTime",
                schema: "System",
                table: "Department",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InsertDateTime",
                schema: "System",
                table: "Department",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "System",
                table: "Department",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDateTime",
                schema: "System",
                table: "Department",
                type: "datetime",
                nullable: true);

            migrationBuilder.InsertData(
                schema: "System",
                table: "Department",
                columns: new[] { "DepartmentId", "CompanyId", "DeleteDateTime", "InsertDateTime", "IsDeleted", "ManagerPersonId", "Name", "ParentId", "UpdateDateTime" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("00000000-0000-0000-0000-000000000000"), null, new DateTime(2026, 7, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), false, null, "واحد های سازمانی", null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "System",
                table: "Department",
                keyColumn: "DepartmentId",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DropColumn(
                name: "DeleteDateTime",
                schema: "System",
                table: "Department");

            migrationBuilder.DropColumn(
                name: "InsertDateTime",
                schema: "System",
                table: "Department");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "System",
                table: "Department");

            migrationBuilder.DropColumn(
                name: "UpdateDateTime",
                schema: "System",
                table: "Department");
        }
    }
}
