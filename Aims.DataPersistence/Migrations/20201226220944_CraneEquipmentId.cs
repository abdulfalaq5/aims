using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class CraneEquipmentId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "Cranes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FuncLoc",
                table: "Cranes",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cranes_EquipmentId",
                table: "Cranes",
                column: "EquipmentId",
                unique: true,
                filter: "[EquipmentId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Cranes_Equipments_EquipmentId",
                table: "Cranes",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cranes_Equipments_EquipmentId",
                table: "Cranes");

            migrationBuilder.DropIndex(
                name: "IX_Cranes_EquipmentId",
                table: "Cranes");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "Cranes");

            migrationBuilder.DropColumn(
                name: "FuncLoc",
                table: "Cranes");
        }
    }
}
