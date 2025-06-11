using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aims.DataPersistence
{
    public partial class MigrRenameMeComponents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ME_ComponentCofs_ME_Components_StaticComponentID",
                table: "ME_ComponentCofs");

            migrationBuilder.DropForeignKey(
                name: "FK_ME_ComponentInspections_ME_Components_MechanicalComponentStaticComponentID",
                table: "ME_ComponentInspections");

            migrationBuilder.DropForeignKey(
                name: "FK_ME_ComponentPofs_ME_Components_StaticComponentID",
                table: "ME_ComponentPofs");

            migrationBuilder.DropForeignKey(
                name: "FK_ME_Components_Areas_AreaID",
                table: "ME_Components");

            migrationBuilder.DropForeignKey(
                name: "FK_ME_Components_Equipments_EquipmentId",
                table: "ME_Components");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ME_Components",
                table: "ME_Components");

            migrationBuilder.RenameTable(
                name: "ME_Components",
                newName: "MeComponents");

            migrationBuilder.RenameIndex(
                name: "IX_ME_Components_Identifier",
                table: "MeComponents",
                newName: "IX_MeComponents_Identifier");

            migrationBuilder.RenameIndex(
                name: "IX_ME_Components_FuncLoc_Identifier",
                table: "MeComponents",
                newName: "IX_MeComponents_FuncLoc_Identifier");

            migrationBuilder.RenameIndex(
                name: "IX_ME_Components_EquipmentId",
                table: "MeComponents",
                newName: "IX_MeComponents_EquipmentId");

            migrationBuilder.RenameIndex(
                name: "IX_ME_Components_AreaID",
                table: "MeComponents",
                newName: "IX_MeComponents_AreaID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MeComponents",
                table: "MeComponents",
                column: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_ComponentCofs_MeComponents_StaticComponentID",
                table: "ME_ComponentCofs",
                column: "StaticComponentID",
                principalTable: "MeComponents",
                principalColumn: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_ComponentInspections_MeComponents_MechanicalComponentStaticComponentID",
                table: "ME_ComponentInspections",
                column: "MechanicalComponentStaticComponentID",
                principalTable: "MeComponents",
                principalColumn: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_ComponentPofs_MeComponents_StaticComponentID",
                table: "ME_ComponentPofs",
                column: "StaticComponentID",
                principalTable: "MeComponents",
                principalColumn: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_MeComponents_Areas_AreaID",
                table: "MeComponents",
                column: "AreaID",
                principalTable: "Areas",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_MeComponents_Equipments_EquipmentId",
                table: "MeComponents",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ME_ComponentCofs_MeComponents_StaticComponentID",
                table: "ME_ComponentCofs");

            migrationBuilder.DropForeignKey(
                name: "FK_ME_ComponentInspections_MeComponents_MechanicalComponentStaticComponentID",
                table: "ME_ComponentInspections");

            migrationBuilder.DropForeignKey(
                name: "FK_ME_ComponentPofs_MeComponents_StaticComponentID",
                table: "ME_ComponentPofs");

            migrationBuilder.DropForeignKey(
                name: "FK_MeComponents_Areas_AreaID",
                table: "MeComponents");

            migrationBuilder.DropForeignKey(
                name: "FK_MeComponents_Equipments_EquipmentId",
                table: "MeComponents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MeComponents",
                table: "MeComponents");

            migrationBuilder.RenameTable(
                name: "MeComponents",
                newName: "ME_Components");

            migrationBuilder.RenameIndex(
                name: "IX_MeComponents_Identifier",
                table: "ME_Components",
                newName: "IX_ME_Components_Identifier");

            migrationBuilder.RenameIndex(
                name: "IX_MeComponents_FuncLoc_Identifier",
                table: "ME_Components",
                newName: "IX_ME_Components_FuncLoc_Identifier");

            migrationBuilder.RenameIndex(
                name: "IX_MeComponents_EquipmentId",
                table: "ME_Components",
                newName: "IX_ME_Components_EquipmentId");

            migrationBuilder.RenameIndex(
                name: "IX_MeComponents_AreaID",
                table: "ME_Components",
                newName: "IX_ME_Components_AreaID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ME_Components",
                table: "ME_Components",
                column: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_ComponentCofs_ME_Components_StaticComponentID",
                table: "ME_ComponentCofs",
                column: "StaticComponentID",
                principalTable: "ME_Components",
                principalColumn: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_ComponentInspections_ME_Components_MechanicalComponentStaticComponentID",
                table: "ME_ComponentInspections",
                column: "MechanicalComponentStaticComponentID",
                principalTable: "ME_Components",
                principalColumn: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_ComponentPofs_ME_Components_StaticComponentID",
                table: "ME_ComponentPofs",
                column: "StaticComponentID",
                principalTable: "ME_Components",
                principalColumn: "StaticComponentID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_Components_Areas_AreaID",
                table: "ME_Components",
                column: "AreaID",
                principalTable: "Areas",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_Components_Equipments_EquipmentId",
                table: "ME_Components",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID");
        }
    }
}
