using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addUserPersmissionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Group_Person_ManagerPersonId",
                schema: "System",
                table: "Group");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupItem_Group_GroupId",
                schema: "System",
                table: "GroupItem");

            migrationBuilder.CreateTable(
                name: "UserPermission",
                schema: "Identity",
                columns: table => new
                {
                    UserPermissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermission", x => x.UserPermissionId);
                    table.ForeignKey(
                        name: "FK_UserPermission_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "Identity",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserPermission_UserId",
                schema: "Identity",
                table: "UserPermission",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Group_Person_ManagerPersonId",
                schema: "System",
                table: "Group",
                column: "ManagerPersonId",
                principalSchema: "Identity",
                principalTable: "Person",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupItem_Group_GroupId",
                schema: "System",
                table: "GroupItem",
                column: "GroupId",
                principalSchema: "System",
                principalTable: "Group",
                principalColumn: "GroupId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Group_Person_ManagerPersonId",
                schema: "System",
                table: "Group");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupItem_Group_GroupId",
                schema: "System",
                table: "GroupItem");

            migrationBuilder.DropTable(
                name: "UserPermission",
                schema: "Identity");

            migrationBuilder.AddForeignKey(
                name: "FK_Group_Person_ManagerPersonId",
                schema: "System",
                table: "Group",
                column: "ManagerPersonId",
                principalSchema: "Identity",
                principalTable: "Person",
                principalColumn: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupItem_Group_GroupId",
                schema: "System",
                table: "GroupItem",
                column: "GroupId",
                principalSchema: "System",
                principalTable: "Group",
                principalColumn: "GroupId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
