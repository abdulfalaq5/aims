using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class hcmlanomaly : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EquipmentDescription",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.DropColumn(
                name: "EquipmentType",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.DropColumn(
                name: "ProcessComponent",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.DropColumn(
                name: "TagNumber",
                table: "Platform_AnomalyRegisters");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EquipmentDescription",
                table: "Platform_AnomalyRegisters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EquipmentType",
                table: "Platform_AnomalyRegisters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessComponent",
                table: "Platform_AnomalyRegisters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TagNumber",
                table: "Platform_AnomalyRegisters",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
