using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class AnomalyRegisters : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Platform_AnomalyRegisters_Platforms_PlatformId",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.DropColumn(
                name: "ReportFileId",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.AlterColumn<int>(
                name: "PlatformId",
                table: "Platform_AnomalyRegisters",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Platform_AnomalyRegisters_Platforms_PlatformId",
                table: "Platform_AnomalyRegisters",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "PlatformId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Platform_AnomalyRegisters_Platforms_PlatformId",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.AlterColumn<int>(
                name: "PlatformId",
                table: "Platform_AnomalyRegisters",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReportFileId",
                table: "Platform_AnomalyRegisters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Platform_AnomalyRegisters_Platforms_PlatformId",
                table: "Platform_AnomalyRegisters",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "PlatformId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
