using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addPlaqueTypesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProvincePlaqueCode_Province_ProvinceId",
                schema: "Core",
                table: "ProvincePlaqueCode");

            migrationBuilder.CreateTable(
                name: "PlaqueType",
                schema: "Core",
                columns: table => new
                {
                    PlaqueTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    P1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    P2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    P3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    P4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaqueType", x => x.PlaqueTypeId);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_ProvincePlaqueCode_Province_ProvinceId",
                schema: "Core",
                table: "ProvincePlaqueCode",
                column: "ProvinceId",
                principalSchema: "Core",
                principalTable: "Province",
                principalColumn: "ProvinceId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProvincePlaqueCode_Province_ProvinceId",
                schema: "Core",
                table: "ProvincePlaqueCode");

            migrationBuilder.DropTable(
                name: "PlaqueType",
                schema: "Core");

            migrationBuilder.AddForeignKey(
                name: "FK_ProvincePlaqueCode_Province_ProvinceId",
                schema: "Core",
                table: "ProvincePlaqueCode",
                column: "ProvinceId",
                principalSchema: "Core",
                principalTable: "Province",
                principalColumn: "ProvinceId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
