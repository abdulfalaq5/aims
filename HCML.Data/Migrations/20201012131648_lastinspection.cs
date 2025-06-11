using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class lastinspection : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LastInspectionYear",
                table: "Pipelines",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 10, 12, 20, 16, 47, 276, DateTimeKind.Local).AddTicks(8042));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastInspectionYear",
                table: "Pipelines");

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 10, 8, 12, 2, 4, 432, DateTimeKind.Local).AddTicks(6702));
        }
    }
}
