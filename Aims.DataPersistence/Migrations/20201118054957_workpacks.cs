using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class workpacks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WorkPacks",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WpNumber = table.Column<string>(maxLength: 50, nullable: true),
                    InstructionRemarks = table.Column<string>(maxLength: 450, nullable: true),
                    StartDate = table.Column<DateTime>(nullable: true),
                    EndDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkPacks", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "WorkPackItems",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentId = table.Column<int>(nullable: true),
                    InspectionScope = table.Column<string>(maxLength: 350, nullable: true),
                    WorkPackId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkPackItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_WorkPackItems_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkPackItems_WorkPacks_WorkPackId",
                        column: x => x.WorkPackId,
                        principalTable: "WorkPacks",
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
                name: "IX_WorkPackItems_EquipmentId",
                table: "WorkPackItems",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkPackItems_WorkPackId",
                table: "WorkPackItems",
                column: "WorkPackId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkPackItems");

            migrationBuilder.DropTable(
                name: "WorkPacks");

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
