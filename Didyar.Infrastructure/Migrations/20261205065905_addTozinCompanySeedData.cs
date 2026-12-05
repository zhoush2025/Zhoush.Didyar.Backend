using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addTozinCompanySeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "System",
                table: "BasicDataType",
                columns: new[] { "BasicDataTypeId", "Code", "DeleteDateTime", "InsertDateTime", "IsDeleted", "Title", "UpdateDateTime" },
                values: new object[] { new Guid("7c7281bc-bda9-4296-8f05-1fbaaf18bfb0"), "TozinCompany", null, null, false, "شرکت های مورد استفاده در توزین", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicDataType",
                keyColumn: "BasicDataTypeId",
                keyValue: new Guid("7c7281bc-bda9-4296-8f05-1fbaaf18bfb0"));
        }
    }
}
