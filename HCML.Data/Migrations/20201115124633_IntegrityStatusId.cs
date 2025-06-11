using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class IntegrityStatusId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetIntegrityStatuses",
                table: "AssetIntegrityStatuses");

            migrationBuilder.AddColumn<int>(
                name: "ID",
                table: "AssetIntegrityStatuses",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "FrequencyInterval",
                table: "AssetIntegrityStatuses",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetIntegrityStatuses",
                table: "AssetIntegrityStatuses",
                column: "ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetIntegrityStatuses",
                table: "AssetIntegrityStatuses");

            migrationBuilder.DropColumn(
                name: "ID",
                table: "AssetIntegrityStatuses");

            migrationBuilder.DropColumn(
                name: "FrequencyInterval",
                table: "AssetIntegrityStatuses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetIntegrityStatuses",
                table: "AssetIntegrityStatuses",
                column: "FuncLoc");
        }
    }
}
