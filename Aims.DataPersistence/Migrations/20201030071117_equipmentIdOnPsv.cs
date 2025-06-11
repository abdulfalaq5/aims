using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class equipmentIdOnPsv : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "PSVComponents",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PSVComponents_EquipmentId",
                table: "PSVComponents",
                column: "EquipmentId",
                unique: true,
                filter: "[EquipmentId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PSVComponents_Equipments_EquipmentId",
                table: "PSVComponents",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PSVComponents_Equipments_EquipmentId",
                table: "PSVComponents");

            migrationBuilder.DropIndex(
                name: "IX_PSVComponents_EquipmentId",
                table: "PSVComponents");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "PSVComponents");
        }
    }
}
