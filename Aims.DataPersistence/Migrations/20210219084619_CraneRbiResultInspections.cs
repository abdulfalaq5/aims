using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class CraneRbiResultInspections : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Crane_RbiResultInspectionDetails",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionLevel = table.Column<string>(nullable: true),
                    CraneRbiResultID = table.Column<int>(nullable: false),
                    InspectionInterval = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crane_RbiResultInspectionDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Crane_RbiResultInspectionDetails_Crane_RbiResults_CraneRbiResultID",
                        column: x => x.CraneRbiResultID,
                        principalTable: "Crane_RbiResults",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ME_Components",
                keyColumn: "StaticComponentID",
                keyValue: 1,
                columns: new[] { "PlanDate", "RBIDate", "StartDate" },
                values: new object[] { new DateTime(2037, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "PSVComponents",
                keyColumn: "PSVComponentID",
                keyValue: 1,
                columns: new[] { "InstallationDate", "PlanDate", "RbiDate", "TestingDate" },
                values: new object[] { new DateTime(2017, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2037, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.CreateIndex(
                name: "IX_Platform_CorrosionAllowanceDatas_PlatformId",
                table: "Platform_CorrosionAllowanceDatas",
                column: "PlatformId");

            migrationBuilder.CreateIndex(
                name: "IX_Crane_RbiResultInspectionDetails_CraneRbiResultID",
                table: "Crane_RbiResultInspectionDetails",
                column: "CraneRbiResultID");

            migrationBuilder.AddForeignKey(
                name: "FK_Platform_CorrosionAllowanceDatas_Platforms_PlatformId",
                table: "Platform_CorrosionAllowanceDatas",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "PlatformId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Platform_CorrosionAllowanceDatas_Platforms_PlatformId",
                table: "Platform_CorrosionAllowanceDatas");

            migrationBuilder.DropTable(
                name: "Crane_RbiResultInspectionDetails");

            migrationBuilder.DropIndex(
                name: "IX_Platform_CorrosionAllowanceDatas_PlatformId",
                table: "Platform_CorrosionAllowanceDatas");

            migrationBuilder.UpdateData(
                table: "ME_Components",
                keyColumn: "StaticComponentID",
                keyValue: 1,
                columns: new[] { "PlanDate", "RBIDate", "StartDate" },
                values: new object[] { new DateTime(2037, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2017, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "PSVComponents",
                keyColumn: "PSVComponentID",
                keyValue: 1,
                columns: new[] { "InstallationDate", "PlanDate", "RbiDate", "TestingDate" },
                values: new object[] { new DateTime(2017, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2037, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2019, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
