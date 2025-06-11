using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class RbiRunsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Crane_RbiResults_Crane_Methodologies_CraneMethodologyID",
                table: "Crane_RbiResults");

            migrationBuilder.DropIndex(
                name: "IX_Crane_RbiResults_CraneMethodologyID",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "CraneMethodologyID",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Crane_RbiResults");

            migrationBuilder.AddColumn<int>(
                name: "CraneID",
                table: "Crane_RbiResults",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CraneRbiRunID",
                table: "Crane_RbiResults",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Crane_RbiRuns",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 250, nullable: true),
                    CraneMethodologyID = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crane_RbiRuns", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Crane_RbiRuns_Crane_Methodologies_CraneMethodologyID",
                        column: x => x.CraneMethodologyID,
                        principalTable: "Crane_Methodologies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 23, 2, 50, 28, 819, DateTimeKind.Local).AddTicks(6575));

            migrationBuilder.CreateIndex(
                name: "IX_Crane_RbiResults_CraneID",
                table: "Crane_RbiResults",
                column: "CraneID");

            migrationBuilder.CreateIndex(
                name: "IX_Crane_RbiResults_CraneRbiRunID",
                table: "Crane_RbiResults",
                column: "CraneRbiRunID");

            migrationBuilder.CreateIndex(
                name: "IX_Crane_RbiRuns_CraneMethodologyID",
                table: "Crane_RbiRuns",
                column: "CraneMethodologyID");

            migrationBuilder.AddForeignKey(
                name: "FK_Crane_RbiResults_Cranes_CraneID",
                table: "Crane_RbiResults",
                column: "CraneID",
                principalTable: "Cranes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Crane_RbiResults_Crane_RbiRuns_CraneRbiRunID",
                table: "Crane_RbiResults",
                column: "CraneRbiRunID",
                principalTable: "Crane_RbiRuns",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Crane_RbiResults_Cranes_CraneID",
                table: "Crane_RbiResults");

            migrationBuilder.DropForeignKey(
                name: "FK_Crane_RbiResults_Crane_RbiRuns_CraneRbiRunID",
                table: "Crane_RbiResults");

            migrationBuilder.DropTable(
                name: "Crane_RbiRuns");

            migrationBuilder.DropIndex(
                name: "IX_Crane_RbiResults_CraneID",
                table: "Crane_RbiResults");

            migrationBuilder.DropIndex(
                name: "IX_Crane_RbiResults_CraneRbiRunID",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "CraneID",
                table: "Crane_RbiResults");

            migrationBuilder.DropColumn(
                name: "CraneRbiRunID",
                table: "Crane_RbiResults");

            migrationBuilder.AddColumn<int>(
                name: "CraneMethodologyID",
                table: "Crane_RbiResults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Crane_RbiResults",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2020, 9, 23, 1, 21, 11, 523, DateTimeKind.Local).AddTicks(3274));

            migrationBuilder.CreateIndex(
                name: "IX_Crane_RbiResults_CraneMethodologyID",
                table: "Crane_RbiResults",
                column: "CraneMethodologyID");

            migrationBuilder.AddForeignKey(
                name: "FK_Crane_RbiResults_Crane_Methodologies_CraneMethodologyID",
                table: "Crane_RbiResults",
                column: "CraneMethodologyID",
                principalTable: "Crane_Methodologies",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
