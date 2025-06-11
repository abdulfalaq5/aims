using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class RenameRcmColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RDASafety",
                table: "RcmAssets",
                newName: "RdaSafety");

            migrationBuilder.RenameColumn(
                name: "RDAOperation",
                table: "RcmAssets",
                newName: "RdaOperation");

            migrationBuilder.RenameColumn(
                name: "RDAEconomic",
                table: "RcmAssets",
                newName: "RdaEconomic");

            migrationBuilder.RenameColumn(
                name: "RDADetectability",
                table: "RcmAssets",
                newName: "RdaDetectability");

            migrationBuilder.AlterColumn<string>(
                name: "RdaSafety",
                table: "RcmAssets",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "RdaOperation",
                table: "RcmAssets",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "RdaEconomic",
                table: "RcmAssets",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "RdaDetectability",
                table: "RcmAssets",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RdaSafety",
                table: "RcmAssets",
                newName: "RDASafety");

            migrationBuilder.RenameColumn(
                name: "RdaOperation",
                table: "RcmAssets",
                newName: "RDAOperation");

            migrationBuilder.RenameColumn(
                name: "RdaEconomic",
                table: "RcmAssets",
                newName: "RDAEconomic");

            migrationBuilder.RenameColumn(
                name: "RdaDetectability",
                table: "RcmAssets",
                newName: "RDADetectability");

            migrationBuilder.AlterColumn<bool>(
                name: "RDASafety",
                table: "RcmAssets",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "RDAOperation",
                table: "RcmAssets",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "RDAEconomic",
                table: "RcmAssets",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "RDADetectability",
                table: "RcmAssets",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
