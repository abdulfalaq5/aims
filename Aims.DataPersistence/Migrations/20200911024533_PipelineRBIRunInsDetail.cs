using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class PipelineRBIRunInsDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pipeline_RbiRunInspectionDetails",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PipelineRbiRunItemID = table.Column<int>(nullable: false),
                    Year = table.Column<int>(nullable: false),
                    Month = table.Column<string>(maxLength: 200, nullable: true),
                    NextInspectionTime = table.Column<DateTime>(nullable: false),
                    InspectionScope = table.Column<string>(maxLength: 200, nullable: true),
                    InspectionMethod = table.Column<string>(maxLength: 200, nullable: true),
                    Inspected = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pipeline_RbiRunInspectionDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Pipeline_RbiRunInspectionDetails_Pipeline_RbiRunItems_PipelineRbiRunItemID",
                        column: x => x.PipelineRbiRunItemID,
                        principalTable: "Pipeline_RbiRunItems",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pipeline_RbiRunInspectionDetails_PipelineRbiRunItemID",
                table: "Pipeline_RbiRunInspectionDetails",
                column: "PipelineRbiRunItemID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pipeline_RbiRunInspectionDetails");
        }
    }
}
