using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aims.DataPersistence
{
    public partial class MechanicalAddMinEffRecomm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cracking_Min_InspectionEffectiveness",
                table: "MeComponents",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Cracking_Min_NoOfInspection",
                table: "MeComponents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "External_Thinning_Min_InspectionEffectiveness",
                table: "MeComponents",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "External_Thinning_Min_NoOfInspection",
                table: "MeComponents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Internal_Thinning_Min_InspectionEffectiveness",
                table: "MeComponents",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Internal_Thinning_Min_NoOfInspection",
                table: "MeComponents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cracking_Min_InspectionEffectiveness",
                table: "MeComponents");

            migrationBuilder.DropColumn(
                name: "Cracking_Min_NoOfInspection",
                table: "MeComponents");

            migrationBuilder.DropColumn(
                name: "External_Thinning_Min_InspectionEffectiveness",
                table: "MeComponents");

            migrationBuilder.DropColumn(
                name: "External_Thinning_Min_NoOfInspection",
                table: "MeComponents");

            migrationBuilder.DropColumn(
                name: "Internal_Thinning_Min_InspectionEffectiveness",
                table: "MeComponents");

            migrationBuilder.DropColumn(
                name: "Internal_Thinning_Min_NoOfInspection",
                table: "MeComponents");
        }
    }
}
