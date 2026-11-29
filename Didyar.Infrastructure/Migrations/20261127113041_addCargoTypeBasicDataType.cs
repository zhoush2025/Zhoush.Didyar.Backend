using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addCargoTypeBasicDataType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "System",
                table: "BasicDataType",
                columns: new[] { "BasicDataTypeId", "Code", "DeleteDateTime", "InsertDateTime", "IsDeleted", "Title", "UpdateDateTime" },
                values: new object[] { new Guid("21248e9d-bbe8-4bde-9306-6806784cef15"), "CargoType", null, null, false, "نوع بار", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "System",
                table: "BasicDataType",
                keyColumn: "BasicDataTypeId",
                keyValue: new Guid("21248e9d-bbe8-4bde-9306-6806784cef15"));
        }
    }
}
