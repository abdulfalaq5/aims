using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class RbiRunTitle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Crane_RbiResults",
                maxLength: 250,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 23, 1, 21, 11, 523, DateTimeKind.Local).AddTicks(3274));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "Crane_RbiResults");

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 20, 14, 58, 37, 265, DateTimeKind.Local).AddTicks(8386));
        }
    }
}
