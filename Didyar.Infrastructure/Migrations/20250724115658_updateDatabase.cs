using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Didyar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Names",
                schema: "Core",
                table: "Gate",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "PictureSize",
                schema: "Core",
                table: "CameraRegion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "Width",
                schema: "Core",
                table: "Camera",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Height",
                schema: "Core",
                table: "Camera",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PictureSize",
                schema: "Core",
                table: "CameraRegion");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "Core",
                table: "Gate",
                newName: "Names");

            migrationBuilder.AlterColumn<int>(
                name: "Width",
                schema: "Core",
                table: "Camera",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Height",
                schema: "Core",
                table: "Camera",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
