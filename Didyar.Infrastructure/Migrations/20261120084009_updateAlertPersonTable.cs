using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateAlertPersonTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "PersonId",
                schema: "Event",
                table: "AlertPerson",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "RecipientType",
                schema: "Event",
                table: "AlertPerson",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecipientType",
                schema: "Event",
                table: "AlertPerson");

            migrationBuilder.AlterColumn<Guid>(
                name: "PersonId",
                schema: "Event",
                table: "AlertPerson",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
