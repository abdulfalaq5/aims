using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class NotificationsLongTextCol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NOTIF_LONGTXT",
                table: "SapNotifications",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ORDER_ACT_FIN_DATE",
                table: "SapNotifications",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ORDER_ACT_FIN_TIME",
                table: "SapNotifications",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ORDER_ACT_STRT_DATE",
                table: "SapNotifications",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ORDER_ACT_STRT_TIME",
                table: "SapNotifications",
                maxLength: 20,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NOTIF_LONGTXT",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "ORDER_ACT_FIN_DATE",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "ORDER_ACT_FIN_TIME",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "ORDER_ACT_STRT_DATE",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "ORDER_ACT_STRT_TIME",
                table: "SapNotifications");
        }
    }
}
