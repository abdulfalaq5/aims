using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class RcmTasks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RCMAssetMaintenanceTasks",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RCMAssetID = table.Column<int>(nullable: false),
                    PMTask = table.Column<string>(maxLength: 350, nullable: true),
                    IntervalReliabilityBased = table.Column<string>(maxLength: 350, nullable: true),
                    Code = table.Column<string>(maxLength: 50, nullable: true),
                    EquiptmentType = table.Column<string>(maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RCMAssetMaintenanceTasks", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RCMAssetMaintenanceTasks_RcmAssets_RCMAssetID",
                        column: x => x.RCMAssetID,
                        principalTable: "RcmAssets",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RCMAssetRecertificationTasks",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RCMAssetID = table.Column<int>(nullable: false),
                    Code = table.Column<string>(maxLength: 50, nullable: true),
                    EquiptmentType = table.Column<string>(maxLength: 250, nullable: true),
                    Activities = table.Column<string>(type: "TEXT", nullable: true),
                    VerifiedDocument = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RCMAssetRecertificationTasks", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RCMAssetRecertificationTasks_RcmAssets_RCMAssetID",
                        column: x => x.RCMAssetID,
                        principalTable: "RcmAssets",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RCMAssetMaintenanceTasks_RCMAssetID",
                table: "RCMAssetMaintenanceTasks",
                column: "RCMAssetID");

            migrationBuilder.CreateIndex(
                name: "IX_RCMAssetRecertificationTasks_RCMAssetID",
                table: "RCMAssetRecertificationTasks",
                column: "RCMAssetID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RCMAssetMaintenanceTasks");

            migrationBuilder.DropTable(
                name: "RCMAssetRecertificationTasks");
        }
    }
}
