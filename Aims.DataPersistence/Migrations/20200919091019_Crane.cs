using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class Crane : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Crane_Methodologies",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 300, nullable: true),
                    SafeWorkingLoad = table.Column<int>(nullable: false),
                    DynamicCoeficient = table.Column<int>(nullable: false),
                    EnvironmentalData = table.Column<int>(nullable: false),
                    FatiqueDamage = table.Column<int>(nullable: false),
                    WallThickness = table.Column<int>(nullable: false),
                    CriticalComponent = table.Column<int>(nullable: false),
                    SeismicZone = table.Column<int>(nullable: false),
                    TypeOfInstallation = table.Column<int>(nullable: false),
                    HazardousInventory = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crane_Methodologies", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Cranes",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemNo = table.Column<string>(maxLength: 100, nullable: true),
                    SerialNo = table.Column<string>(maxLength: 100, nullable: true),
                    ModelNo = table.Column<string>(maxLength: 100, nullable: true),
                    UnitType = table.Column<string>(maxLength: 200, nullable: true),
                    BoomLength = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    Manufacturer = table.Column<string>(maxLength: 250, nullable: true),
                    YearBuilt = table.Column<int>(nullable: false),
                    OperatedSince = table.Column<int>(nullable: false),
                    EngineManufacturer = table.Column<string>(maxLength: 250, nullable: true),
                    EngineNumber = table.Column<string>(maxLength: 250, nullable: true),
                    Location = table.Column<string>(maxLength: 450, nullable: true),
                    TypeOfInstallation = table.Column<string>(maxLength: 250, nullable: true),
                    HazardousInventory = table.Column<bool>(nullable: false),
                    EnvironmentalData = table.Column<string>(maxLength: 450, nullable: true),
                    WindSpeedManufacturerDesign = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    WindSpeedReratedDesign = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    WindSpeedActualSiteData = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    WaveHeightManufacturerDesign = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    WaveHeightReratedDesign = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    WaveHeightActualSiteData = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    OffBoardDynamicFactor = table.Column<string>(maxLength: 450, nullable: true),
                    MinOffboard = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    MaxOffboard = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CraneWeight = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CalculatedFatiqueDamage = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PeakGroundAccelaration = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    CraneCapacity = table.Column<string>(maxLength: 250, nullable: true),
                    UseAsPersonalTransfer = table.Column<bool>(nullable: false),
                    Price = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    PeopleDesc = table.Column<string>(maxLength: 150, nullable: true),
                    AssetProductionDesc = table.Column<string>(maxLength: 150, nullable: true),
                    EnvironmentDesc = table.Column<string>(maxLength: 150, nullable: true),
                    ReputationDesc = table.Column<string>(maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cranes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Crane_MethodologyScores",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Upper = table.Column<decimal>(nullable: true),
                    Lower = table.Column<decimal>(nullable: true),
                    Bin = table.Column<int>(nullable: false),
                    Description = table.Column<string>(maxLength: 350, nullable: true),
                    BinLetter = table.Column<string>(maxLength: 5, nullable: true),
                    AssesmentType = table.Column<string>(maxLength: 100, nullable: true),
                    CraneMethodologyId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crane_MethodologyScores", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Crane_MethodologyScores_Crane_Methodologies_CraneMethodologyId",
                        column: x => x.CraneMethodologyId,
                        principalTable: "Crane_Methodologies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Crane_ComponentInspections",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CraneId = table.Column<int>(nullable: false),
                    ComponentName = table.Column<string>(maxLength: 150, nullable: true),
                    WallThickness = table.Column<string>(maxLength: 250, nullable: true),
                    Condition = table.Column<string>(maxLength: 250, nullable: true),
                    Note = table.Column<string>(maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crane_ComponentInspections", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Crane_ComponentInspections_Cranes_CraneId",
                        column: x => x.CraneId,
                        principalTable: "Cranes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Crane_ReportFiles",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 350, nullable: false),
                    Year = table.Column<int>(nullable: false),
                    ReportCategory = table.Column<string>(maxLength: 250, nullable: false),
                    DownloadUrl = table.Column<string>(maxLength: 500, nullable: false),
                    CraneId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crane_ReportFiles", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Crane_ReportFiles_Cranes_CraneId",
                        column: x => x.CraneId,
                        principalTable: "Cranes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Crane_ComponentInspections_CraneId",
                table: "Crane_ComponentInspections",
                column: "CraneId");

            migrationBuilder.CreateIndex(
                name: "IX_Crane_MethodologyScores_CraneMethodologyId",
                table: "Crane_MethodologyScores",
                column: "CraneMethodologyId");

            migrationBuilder.CreateIndex(
                name: "IX_Crane_ReportFiles_CraneId",
                table: "Crane_ReportFiles",
                column: "CraneId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Crane_ComponentInspections");

            migrationBuilder.DropTable(
                name: "Crane_MethodologyScores");

            migrationBuilder.DropTable(
                name: "Crane_ReportFiles");

            migrationBuilder.DropTable(
                name: "Crane_Methodologies");

            migrationBuilder.DropTable(
                name: "Cranes");
        }
    }
}
