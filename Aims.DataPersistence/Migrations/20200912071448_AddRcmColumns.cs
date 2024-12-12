using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class AddRcmColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlternatePartNumber",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "Comments",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "PartNumber",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "ReferenceNumber",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "ReliabilityModel",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "SimilarTo",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "Supplier",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "URD",
                table: "RcmAssets");

            migrationBuilder.AddColumn<int>(
                name: "Di",
                table: "RcmAssets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EquiptmentType",
                table: "RcmAssets",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Oi",
                table: "RcmAssets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "RDADetectability",
                table: "RcmAssets",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RDAEconomic",
                table: "RcmAssets",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RDAOperation",
                table: "RcmAssets",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RDASafety",
                table: "RcmAssets",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RPNi",
                table: "RcmAssets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RiskCategory",
                table: "RcmAssets",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Si",
                table: "RcmAssets",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TaskListHCML",
                table: "RcmAssets",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaskListMigas",
                table: "RcmAssets",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RcmTaskLists",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(maxLength: 50, nullable: true),
                    EquiptmentType = table.Column<string>(maxLength: 250, nullable: true),
                    IntervalReliabilityBased = table.Column<string>(maxLength: 350, nullable: true),
                    Activities = table.Column<string>(type: "TEXT", nullable: true),
                    VerifiedDocument = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RcmTaskLists", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RcmTaskLists");

            migrationBuilder.DropColumn(
                name: "Di",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "EquiptmentType",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "Oi",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "RDADetectability",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "RDAEconomic",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "RDAOperation",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "RDASafety",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "RPNi",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "RiskCategory",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "Si",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "TaskListHCML",
                table: "RcmAssets");

            migrationBuilder.DropColumn(
                name: "TaskListMigas",
                table: "RcmAssets");

            migrationBuilder.AddColumn<string>(
                name: "AlternatePartNumber",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comments",
                table: "RcmAssets",
                type: "TEXT",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartNumber",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceNumber",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReliabilityModel",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SimilarTo",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Supplier",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "URD",
                table: "RcmAssets",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }
    }
}
