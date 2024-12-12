using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class EquipmentStrategyType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StrategyType",
                table: "Equipments",
                maxLength: 100,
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StrategyType",
                table: "Equipments");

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
