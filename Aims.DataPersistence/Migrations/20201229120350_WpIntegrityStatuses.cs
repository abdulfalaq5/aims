using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class WpIntegrityStatuses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WorkOrderNumber",
                table: "AssetIntegrityStatuses",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkPackId",
                table: "AssetIntegrityStatuses",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetIntegrityStatuses_WorkPackId",
                table: "AssetIntegrityStatuses",
                column: "WorkPackId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetIntegrityStatuses_WorkPacks_WorkPackId",
                table: "AssetIntegrityStatuses",
                column: "WorkPackId",
                principalTable: "WorkPacks",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetIntegrityStatuses_WorkPacks_WorkPackId",
                table: "AssetIntegrityStatuses");

            migrationBuilder.DropIndex(
                name: "IX_AssetIntegrityStatuses_WorkPackId",
                table: "AssetIntegrityStatuses");

            migrationBuilder.DropColumn(
                name: "WorkOrderNumber",
                table: "AssetIntegrityStatuses");

            migrationBuilder.DropColumn(
                name: "WorkPackId",
                table: "AssetIntegrityStatuses");
        }
    }
}
