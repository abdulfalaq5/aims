using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class EquipmentIdForeignKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "Platforms",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "Pipelines",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "ME_Components",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Platforms_EquipmentId",
                table: "Platforms",
                column: "EquipmentId",
                unique: true,
                filter: "[EquipmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Pipelines_EquipmentId",
                table: "Pipelines",
                column: "EquipmentId",
                unique: true,
                filter: "[EquipmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ME_Components_EquipmentId",
                table: "ME_Components",
                column: "EquipmentId",
                unique: true,
                filter: "[EquipmentId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_Components_Equipments_EquipmentId",
                table: "ME_Components",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pipelines_Equipments_EquipmentId",
                table: "Pipelines",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Platforms_Equipments_EquipmentId",
                table: "Platforms",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ME_Components_Equipments_EquipmentId",
                table: "ME_Components");

            migrationBuilder.DropForeignKey(
                name: "FK_Pipelines_Equipments_EquipmentId",
                table: "Pipelines");

            migrationBuilder.DropForeignKey(
                name: "FK_Platforms_Equipments_EquipmentId",
                table: "Platforms");

            migrationBuilder.DropIndex(
                name: "IX_Platforms_EquipmentId",
                table: "Platforms");

            migrationBuilder.DropIndex(
                name: "IX_Pipelines_EquipmentId",
                table: "Pipelines");

            migrationBuilder.DropIndex(
                name: "IX_ME_Components_EquipmentId",
                table: "ME_Components");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "Platforms");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "Pipelines");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "ME_Components");

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 10, 24, 11, 44, 45, 310, DateTimeKind.Local).AddTicks(150));
        }
    }
}
