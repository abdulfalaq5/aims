using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class TimeStamps : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ME_ComponentInspections",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ME_ComponentInspections",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "ME_ComponentInspections",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ME_ComponentInspections",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ME_ComponentInspections");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ME_ComponentInspections");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ME_ComponentInspections");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ME_ComponentInspections");
        }
    }
}
