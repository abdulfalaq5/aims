using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class reratedAllowNull : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "WindSpeedReratedDesign",
                table: "Cranes",
                type: "decimal(12,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "WaveHeightReratedDesign",
                table: "Cranes",
                type: "decimal(12,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,3)");

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 10, 8, 12, 2, 4, 432, DateTimeKind.Local).AddTicks(6702));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "WindSpeedReratedDesign",
                table: "Cranes",
                type: "decimal(12,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "WaveHeightReratedDesign",
                table: "Cranes",
                type: "decimal(12,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,3)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 10, 7, 2, 5, 37, 988, DateTimeKind.Local).AddTicks(4652));
        }
    }
}
