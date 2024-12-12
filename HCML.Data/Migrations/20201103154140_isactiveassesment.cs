using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class isactiveassesment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Platform_RBIAssesments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Pipeline_RbiRunItems",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Crane_RbiResults",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Platform_RBIAssesments");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Pipeline_RbiRunItems");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Crane_RbiResults");
        }
    }
}
