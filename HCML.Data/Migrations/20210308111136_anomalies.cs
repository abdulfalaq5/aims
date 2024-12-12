using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class anomalies : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Platform_AnomalyRegisters",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Platform_AnomalyRegisters",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Platform_AnomalyRegisters",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "Platform_AnomalyRegisters",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Platform_AnomalyRegisters");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "Platform_AnomalyRegisters");
        }
    }
}
