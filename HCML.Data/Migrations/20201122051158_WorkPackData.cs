using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class WorkPackData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "WorkPacks");

            migrationBuilder.AlterColumn<string>(
                name: "WpNumber",
                table: "WorkPacks",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "WorkPacks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectionScope",
                table: "WorkPacks",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TargetDate",
                table: "WorkPacks",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ME_Components",
                keyColumn: "StaticComponentID",
                keyValue: 1,
                columns: new[] { "PlanDate", "RBIDate", "StartDate" },
                values: new object[] { new DateTime(2037, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "PSVComponents",
                keyColumn: "PSVComponentID",
                keyValue: 1,
                columns: new[] { "InstallationDate", "PlanDate", "RbiDate", "TestingDate" },
                values: new object[] { new DateTime(2017, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2037, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.CreateIndex(
                name: "IX_WorkPacks_EquipmentId",
                table: "WorkPacks",
                column: "EquipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkPacks_Equipments_EquipmentId",
                table: "WorkPacks",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkPacks_Equipments_EquipmentId",
                table: "WorkPacks");

            migrationBuilder.DropIndex(
                name: "IX_WorkPacks_EquipmentId",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "InspectionScope",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "TargetDate",
                table: "WorkPacks");

            migrationBuilder.AlterColumn<string>(
                name: "WpNumber",
                table: "WorkPacks",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 50);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "WorkPacks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "WorkPacks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ME_Components",
                keyColumn: "StaticComponentID",
                keyValue: 1,
                columns: new[] { "PlanDate", "RBIDate", "StartDate" },
                values: new object[] { new DateTime(2037, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "PSVComponents",
                keyColumn: "PSVComponentID",
                keyValue: 1,
                columns: new[] { "InstallationDate", "PlanDate", "RbiDate", "TestingDate" },
                values: new object[] { new DateTime(2017, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2037, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
