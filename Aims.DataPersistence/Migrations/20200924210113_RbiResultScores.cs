using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class RbiResultScores : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ScoreAssesmentType",
                table: "Crane_RbiResults",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScoreBin",
                table: "Crane_RbiResults",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ScoreBinLetter",
                table: "Crane_RbiResults",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScoreDescription",
                table: "Crane_RbiResults",
                maxLength: 350,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 25, 4, 1, 11, 565, DateTimeKind.Local).AddTicks(4726));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ScoreAssesmentType",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "ScoreBin",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "ScoreBinLetter",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "ScoreDescription",
                table: "Crane_RbiResults");

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 23, 2, 50, 28, 819, DateTimeKind.Local).AddTicks(6575));
        }
    }
}
