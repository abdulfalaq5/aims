using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aims.DataPersistence
{
    public partial class AddMechanicalRiskRankings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Crane_ComponentInspections_Cranes_CraneId",
                table: "Crane_ComponentInspections");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Crane_ComponentInspections",
                table: "Crane_ComponentInspections");

            migrationBuilder.RenameTable(
                name: "Crane_ComponentInspections",
                newName: "CraneComponentInspections");

            migrationBuilder.RenameIndex(
                name: "IX_Crane_ComponentInspections_CraneId",
                table: "CraneComponentInspections",
                newName: "IX_CraneComponentInspections_CraneId");

            migrationBuilder.AddColumn<string>(
                name: "RiskRankingPlanDate",
                table: "ME_Components",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RiskRankingPlanDateWithInspection",
                table: "ME_Components",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RiskRankingRbiDate",
                table: "ME_Components",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CraneComponentInspections",
                table: "CraneComponentInspections",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_CraneComponentInspections_Cranes_CraneId",
                table: "CraneComponentInspections",
                column: "CraneId",
                principalTable: "Cranes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CraneComponentInspections_Cranes_CraneId",
                table: "CraneComponentInspections");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CraneComponentInspections",
                table: "CraneComponentInspections");

            migrationBuilder.DropColumn(
                name: "RiskRankingPlanDate",
                table: "ME_Components");

            migrationBuilder.DropColumn(
                name: "RiskRankingPlanDateWithInspection",
                table: "ME_Components");

            migrationBuilder.DropColumn(
                name: "RiskRankingRbiDate",
                table: "ME_Components");

            migrationBuilder.RenameTable(
                name: "CraneComponentInspections",
                newName: "Crane_ComponentInspections");

            migrationBuilder.RenameIndex(
                name: "IX_CraneComponentInspections_CraneId",
                table: "Crane_ComponentInspections",
                newName: "IX_Crane_ComponentInspections_CraneId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Crane_ComponentInspections",
                table: "Crane_ComponentInspections",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Crane_ComponentInspections_Cranes_CraneId",
                table: "Crane_ComponentInspections",
                column: "CraneId",
                principalTable: "Cranes",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
