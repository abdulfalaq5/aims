using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class StretchDataType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "CorrosionRate",
                table: "Pipeline_Sections",
                type: "decimal(12,5)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,4)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "CorrosionRate",
                table: "Pipeline_Sections",
                type: "decimal(12,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,5)");
        }
    }
}
