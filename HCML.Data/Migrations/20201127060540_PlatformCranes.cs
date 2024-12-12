using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class PlatformCranes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Internal_Thinning_CalculatedCR",
                table: "ME_Components",
                type: "decimal(12,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "PlatformId",
                table: "Cranes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cranes_PlatformId",
                table: "Cranes",
                column: "PlatformId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cranes_Platforms_PlatformId",
                table: "Cranes",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "PlatformId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cranes_Platforms_PlatformId",
                table: "Cranes");

            migrationBuilder.DropIndex(
                name: "IX_Cranes_PlatformId",
                table: "Cranes");

            migrationBuilder.DropColumn(
                name: "PlatformId",
                table: "Cranes");

            migrationBuilder.AlterColumn<decimal>(
                name: "Internal_Thinning_CalculatedCR",
                table: "ME_Components",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,3)");
        }
    }
}
