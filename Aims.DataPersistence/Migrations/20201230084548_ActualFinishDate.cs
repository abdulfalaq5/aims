using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class ActualFinishDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ActualFinishDate",
                table: "AssetIntegrityStatuses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualStartDate",
                table: "AssetIntegrityStatuses",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActualFinishDate",
                table: "AssetIntegrityStatuses");

            migrationBuilder.DropColumn(
                name: "ActualStartDate",
                table: "AssetIntegrityStatuses");
        }
    }
}
