using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class AddSapNotificationV2Fields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FAILURE_MODE",
                table: "SapNotifications",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAILURE_MODE_DESC",
                table: "SapNotifications",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAILURE_DETAIL",
                table: "SapNotifications",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAILURE_DETAIL_DESC",
                table: "SapNotifications",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAILURE_CAUSE",
                table: "SapNotifications",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAILURE_CAUSE_DESC",
                table: "SapNotifications",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ASSET_CLASS",
                table: "SapNotifications",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ASSET_REPLACED_REPAIR",
                table: "SapNotifications",
                maxLength: 500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FAILURE_MODE",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "FAILURE_MODE_DESC",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "FAILURE_DETAIL",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "FAILURE_DETAIL_DESC",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "FAILURE_CAUSE",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "FAILURE_CAUSE_DESC",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "ASSET_CLASS",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "ASSET_REPLACED_REPAIR",
                table: "SapNotifications");
        }
    }
}

