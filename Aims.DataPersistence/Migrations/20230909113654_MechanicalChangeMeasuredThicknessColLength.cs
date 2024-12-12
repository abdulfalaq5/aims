using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aims.DataPersistence
{
    public partial class MechanicalChangeMeasuredThicknessColLength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Internal_Thinning_MeasuredThickness",
                table: "MeComponents",
                type: "decimal(12,8)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,3)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Internal_Thinning_MeasuredThickness",
                table: "MeComponents",
                type: "decimal(12,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,8)");
        }
    }
}
