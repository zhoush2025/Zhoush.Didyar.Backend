using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addCompanyIdToRoleTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MenuAction_Menu_MenuId",
                schema: "Identity",
                table: "MenuAction");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                schema: "Identity",
                table: "Role",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_MenuAction_Menu_MenuId",
                schema: "Identity",
                table: "MenuAction",
                column: "MenuId",
                principalSchema: "Identity",
                principalTable: "Menu",
                principalColumn: "MenuId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MenuAction_Menu_MenuId",
                schema: "Identity",
                table: "MenuAction");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                schema: "Identity",
                table: "Role");

            migrationBuilder.AddForeignKey(
                name: "FK_MenuAction_Menu_MenuId",
                schema: "Identity",
                table: "MenuAction",
                column: "MenuId",
                principalSchema: "Identity",
                principalTable: "Menu",
                principalColumn: "MenuId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
