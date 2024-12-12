using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aims.DataPersistence
{
    public partial class wpnumber_no_unique : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkPacks_WpNumber",
                table: "WorkPacks");

            migrationBuilder.CreateIndex(
                name: "IX_WorkPacks_WpNumber",
                table: "WorkPacks",
                column: "WpNumber");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkPacks_WpNumber",
                table: "WorkPacks");

            migrationBuilder.CreateIndex(
                name: "IX_WorkPacks_WpNumber",
                table: "WorkPacks",
                column: "WpNumber",
                unique: true);
        }
    }
}
