using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class EquipmentIdRcm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "RcmAssets",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RcmAssets_EquipmentId",
                table: "RcmAssets",
                column: "EquipmentId",
                unique: true,
                filter: "[EquipmentId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_RcmAssets_Equipments_EquipmentId",
                table: "RcmAssets",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RcmAssets_Equipments_EquipmentId",
                table: "RcmAssets");

            migrationBuilder.DropIndex(
                name: "IX_RcmAssets_EquipmentId",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "RcmAssets");
        }
    }
}
