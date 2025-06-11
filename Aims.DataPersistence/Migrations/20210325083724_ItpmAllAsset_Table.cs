using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class ItpmAllAsset_Table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Itpm_AllAsset",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Month = table.Column<string>(maxLength: 150, nullable: true),
                    Year = table.Column<int>(nullable: false),
                    Compliance = table.Column<int>(nullable: false),
                    AllPm = table.Column<int>(nullable: false),
                    DateStamp = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Itpm_AllAsset", x => x.ID);
                });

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Itpm_AllAsset");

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
        }
    }
}
