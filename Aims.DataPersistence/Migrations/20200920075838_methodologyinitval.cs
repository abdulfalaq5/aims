using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class methodologyinitval : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Crane_RbiResults",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CraneMethodologyID = table.Column<int>(nullable: false),
                    SafeWorkingLoad = table.Column<int>(nullable: false),
                    DynamicCoeficient = table.Column<int>(nullable: false),
                    EnvironmentalData = table.Column<int>(nullable: false),
                    FatiqueDamage = table.Column<int>(nullable: false),
                    WallThickness = table.Column<int>(nullable: false),
                    CriticalComponent = table.Column<int>(nullable: false),
                    SeismicZone = table.Column<int>(nullable: false),
                    TypeOfInstallation = table.Column<int>(nullable: false),
                    HazardousInventory = table.Column<int>(nullable: false),
                    PeopleDesc = table.Column<string>(maxLength: 100, nullable: true),
                    PeopleCategory = table.Column<string>(maxLength: 10, nullable: true),
                    AssetDesc = table.Column<string>(maxLength: 100, nullable: true),
                    AssetCategory = table.Column<string>(maxLength: 10, nullable: true),
                    EnvironmentDesc = table.Column<string>(maxLength: 100, nullable: true),
                    EnvironmentCategory = table.Column<string>(maxLength: 10, nullable: true),
                    ReputationDesc = table.Column<string>(maxLength: 100, nullable: true),
                    ReputationCategory = table.Column<string>(maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crane_RbiResults", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Crane_RbiResults_Crane_Methodologies_CraneMethodologyID",
                        column: x => x.CraneMethodologyID,
                        principalTable: "Crane_Methodologies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Crane_Methodologies",
                columns: new[] { "ID", "CreatedBy", "CreatedOn", "CriticalComponent", "DynamicCoeficient", "EnvironmentalData", "FatiqueDamage", "HazardousInventory", "ModifiedBy", "ModifiedOn", "Name", "SafeWorkingLoad", "SeismicZone", "TypeOfInstallation", "WallThickness" },
                values: new object[] { 1, "system", new DateTime(2020, 9, 20, 14, 58, 37, 265, DateTimeKind.Local).AddTicks(8386), 7, 4, 5, 10, 4, null, null, "Crane Method", 7, 2, 5, 5 });

            migrationBuilder.InsertData(
                table: "Crane_MethodologyScores",
                columns: new[] { "ID", "AssesmentType", "Bin", "BinLetter", "CraneMethodologyId", "Description", "Lower", "Upper" },
                values: new object[,]
                {
                    { 1, "LOF", 1, null, 1, "Highly Robust", 0m, 93.8m },
                    { 2, "LOF", 2, null, 1, "Robust", 93.85m, 101.45m },
                    { 3, "LOF", 3, null, 1, "Moderately Robust", 101.5m, 108.75m },
                    { 4, "LOF", 4, null, 1, "Minimally Robust", 108.8m, 117.8m },
                    { 5, "LOF", 5, null, 1, "Non-Robust", 117.8m, 200m },
                    { 6, "COF", 0, "E", 1, "Slight Effect", null, null },
                    { 7, "COF", 0, "D", 1, "Minor Effect", null, null },
                    { 8, "COF", 0, "C", 1, "Moderate Effect", null, null },
                    { 9, "COF", 0, "B", 1, "Major Effect", null, null },
                    { 10, "COF", 0, "A", 1, "Massive Effect", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Crane_RbiResults_CraneMethodologyID",
                table: "Crane_RbiResults",
                column: "CraneMethodologyID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Crane_RbiResults");

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Crane_MethodologyScores",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Crane_Methodologies",
                keyColumn: "ID",
                keyValue: 1);
        }
    }
}
