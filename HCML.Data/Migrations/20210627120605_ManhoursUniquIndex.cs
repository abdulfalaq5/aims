using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class ManhoursUniquIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ManHours_AssetType_InspectionScope",
                table: "ManHours",
                columns: new[] { "AssetType", "InspectionScope" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ManHours_AssetType_InspectionScope",
                table: "ManHours");
        }
    }
}
