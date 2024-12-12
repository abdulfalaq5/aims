using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class WpNumOfPeopleDuration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Duration",
                table: "WorkPacks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfCapacities",
                table: "WorkPacks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Work",
                table: "WorkPacks",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duration",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "NumberOfCapacities",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "Work",
                table: "WorkPacks");
        }
    }
}
