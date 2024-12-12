using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class FatiguePipeSupportQuality : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExternalThinningEstimatedExternalCr",
                table: "ME_ComponentInspections");

            migrationBuilder.AddColumn<string>(
                name: "InternalThinningCrMethod",
                table: "ME_ComponentInspections",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PipeSupportQuality",
                table: "ME_ComponentInspections",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternalThinningCrMethod",
                table: "ME_ComponentInspections");

            migrationBuilder.DropColumn(
                name: "PipeSupportQuality",
                table: "ME_ComponentInspections");

            migrationBuilder.AddColumn<decimal>(
                name: "ExternalThinningEstimatedExternalCr",
                table: "ME_ComponentInspections",
                type: "decimal(12,3)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
