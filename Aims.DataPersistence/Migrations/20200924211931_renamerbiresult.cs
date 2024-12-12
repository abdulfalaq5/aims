using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class renamerbiresult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<string>(
                name: "ScoreCofBinLetter",
                table: "Crane_RbiResults",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScoreCofDescription",
                table: "Crane_RbiResults",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScoreLofBin",
                table: "Crane_RbiResults",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ScoreLofDescription",
                table: "Crane_RbiResults",
                maxLength: 350,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 25, 4, 19, 30, 138, DateTimeKind.Local).AddTicks(4074));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ScoreCofBinLetter",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "ScoreCofDescription",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "ScoreLofBin",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "ScoreLofDescription",
                table: "Crane_RbiResults");

            migrationBuilder.AddColumn<string>(
                name: "ScoreAssesmentType",
                table: "Crane_RbiResults",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScoreBin",
                table: "Crane_RbiResults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ScoreBinLetter",
                table: "Crane_RbiResults",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScoreDescription",
                table: "Crane_RbiResults",
                type: "nvarchar(350)",
                maxLength: 350,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 25, 4, 1, 11, 565, DateTimeKind.Local).AddTicks(4726));
        }
    }
}
