using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class EquipmnFunclocIdx : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "SapSyncOperations",
                maxLength: 230,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_FuncLoc",
                table: "Equipments",
                column: "FuncLoc");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Equipments_FuncLoc",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "SapSyncOperations");
        }
    }
}
