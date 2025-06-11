using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class assesmentScoreIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Platform_RBIAssesmentScores_AssesmentType",
                table: "Platform_RBIAssesmentScores",
                column: "AssesmentType");

            migrationBuilder.CreateIndex(
                name: "IX_Platform_RBIAssesmentScores_BinLetter",
                table: "Platform_RBIAssesmentScores",
                column: "BinLetter");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Platform_RBIAssesmentScores_AssesmentType",
                table: "Platform_RBIAssesmentScores");

            migrationBuilder.DropIndex(
                name: "IX_Platform_RBIAssesmentScores_BinLetter",
                table: "Platform_RBIAssesmentScores");
        }
    }
}
