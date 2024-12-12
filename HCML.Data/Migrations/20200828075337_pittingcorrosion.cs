using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class pittingcorrosion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PittingCorrosion_InspectionEffectiveness",
                table: "Pipeline_Sections",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PittingCorrosion_Susceptibility",
                table: "Pipeline_Sections",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PittingCorrosion_InspectionEffectiveness",
                table: "Pipeline_Sections");

            migrationBuilder.DropColumn(
                name: "PittingCorrosion_Susceptibility",
                table: "Pipeline_Sections");
        }
    }
}
