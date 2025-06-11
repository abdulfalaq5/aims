using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class initCrane : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cranes",
                columns: new[] { "ID", "AssetProductionDesc", "BoomLength", "CalculatedFatiqueDamage", "CraneCapacity", "CraneWeight", "EngineManufacturer", "EngineNumber", "EnvironmentDesc", "EnvironmentalData", "HazardousInventory", "ItemNo", "Location", "Manufacturer", "MaxOffboard", "MinOffboard", "ModelNo", "OffBoardDynamicFactor", "OperatedSince", "PeakGroundAccelaration", "PeopleDesc", "Price", "ReputationDesc", "SerialNo", "TypeOfInstallation", "UnitType", "UseAsPersonalTransfer", "WaveHeightActualSiteData", "WaveHeightManufacturerDesign", "WaveHeightReratedDesign", "WindSpeedActualSiteData", "WindSpeedManufacturerDesign", "WindSpeedReratedDesign", "YearBuilt" },
                values: new object[] { 1, null, 24m, 0.473m, "Original as manufactured with design verification test", 32.325m, "Cummin Motor", "0551-010528236", null, "as manufactured data > actual site condition data", true, "T-1001", "BD WHP, Offshore South Madura, East Java", "Appleton Marine Inc.", 2.18m, 2m, "SB320-70", "Dynamic coefficient offboard lift 2.0 - 2.5", 2015, 0.25m, null, 128.889m, null, "19131", "Unmanned platform", "Pedestal crane - stick boom", false, 2.3m, 2.3m, 0m, 14.3m, 18.3m, 0m, 2014 });

            migrationBuilder.InsertData(
                table: "Crane_ComponentInspections",
                columns: new[] { "ID", "ComponentName", "Condition", "CraneId", "Note", "WallThickness" },
                values: new object[,]
                {
                    { 1, "Overall", "Critical items originally in good condition based on inspection", 1, null, "No thinning" },
                    { 2, "Boom", "Critical items originally in good condition based on inspection", 1, null, "No thinning" },
                    { 3, "Pedestal", "Critical items originally in good condition based on inspection", 1, null, "No thinning" },
                    { 4, "Luffing Cylinder", "Critical items originally in good condition based on inspection", 1, null, "No thinning" },
                    { 5, "Heel pin", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" },
                    { 6, "Jib", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" },
                    { 7, "Kingpost", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" },
                    { 8, "Swing circle transition piece", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" },
                    { 9, "Fasteners", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" },
                    { 10, "Bolts", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" },
                    { 11, "Nuts", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" },
                    { 12, "Welds", "Critical items originally in good condition based on inspection", 1, null, "Not applicable" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Crane_ComponentInspections",
                keyColumn: "ID",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Cranes",
                keyColumn: "ID",
                keyValue: 1);
        }
    }
}
