using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class AddIntegrityStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetIntegrityStatuses",
                columns: table => new
                {
                    FuncLoc = table.Column<string>(maxLength: 250, nullable: false),
                    SAPNumber = table.Column<string>(maxLength: 100, nullable: true),
                    EquipmentId = table.Column<int>(nullable: true),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    Installed = table.Column<bool>(nullable: false),
                    Class = table.Column<string>(maxLength: 18, nullable: true),
                    ObjectType = table.Column<string>(maxLength: 10, nullable: true),
                    Manufacturer = table.Column<string>(maxLength: 30, nullable: true),
                    ModelNumber = table.Column<string>(maxLength: 20, nullable: true),
                    SinasNo = table.Column<string>(maxLength: 25, nullable: true),
                    PlannerGroup = table.Column<string>(maxLength: 5, nullable: true),
                    MainWorkCenter = table.Column<string>(maxLength: 10, nullable: true),
                    StrategyType = table.Column<string>(maxLength: 350, nullable: true),
                    InspectionType = table.Column<string>(maxLength: 350, nullable: true),
                    PlanDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    Status = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetIntegrityStatuses", x => x.FuncLoc);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetIntegrityStatuses");
        }
    }
}
