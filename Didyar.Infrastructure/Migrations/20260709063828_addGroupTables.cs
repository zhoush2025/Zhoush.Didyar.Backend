using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addGroupTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Group",
                schema: "System",
                columns: table => new
                {
                    GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManagerPersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ParentGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Group", x => x.GroupId);
                    table.ForeignKey(
                        name: "FK_Group_Person_ManagerPersonId",
                        column: x => x.ManagerPersonId,
                        principalSchema: "Identity",
                        principalTable: "Person",
                        principalColumn: "PersonId");
                });

            migrationBuilder.CreateTable(
                name: "GroupItem",
                schema: "System",
                columns: table => new
                {
                    GroupItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemType = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupItem", x => x.GroupItemId);
                    table.ForeignKey(
                        name: "FK_GroupItem_Group_GroupId",
                        column: x => x.GroupId,
                        principalSchema: "System",
                        principalTable: "Group",
                        principalColumn: "GroupId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "System",
                table: "Group",
                columns: new[] { "GroupId", "DeleteDateTime", "InsertDateTime", "IsDeleted", "ManagerPersonId", "Name", "ParentGroupId", "UpdateDateTime" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), null, new DateTime(2026, 7, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), false, null, "گروه ها", null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Group_ManagerPersonId",
                schema: "System",
                table: "Group",
                column: "ManagerPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupItem_GroupId",
                schema: "System",
                table: "GroupItem",
                column: "GroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupItem",
                schema: "System");

            migrationBuilder.DropTable(
                name: "Group",
                schema: "System");
        }
    }
}
