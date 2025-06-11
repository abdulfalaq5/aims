using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class ManhoursUniqueKeyAlter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ManHours_AssetType_InspectionScope",
                table: "ManHours");

            migrationBuilder.CreateIndex(
                name: "IX_ManHours_AssetType_AssetSubType_InspectionScope",
                table: "ManHours",
                columns: new[] { "AssetType", "AssetSubType", "InspectionScope" },
                unique: true,
                filter: "[AssetSubType] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ManHours_AssetType_AssetSubType_InspectionScope",
                table: "ManHours");

            migrationBuilder.CreateIndex(
                name: "IX_ManHours_AssetType_InspectionScope",
                table: "ManHours",
                columns: new[] { "AssetType", "InspectionScope" },
                unique: true);
        }
    }
}
