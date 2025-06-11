using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class WorkpacksAudits : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "WorkPacks",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "WorkPacks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "WorkPacks",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "WorkPacks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "WorkPacks");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "WorkPacks");
        }
    }
}
