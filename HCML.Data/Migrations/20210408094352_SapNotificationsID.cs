using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class SapNotificationsID : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SapNotifications",
                table: "SapNotifications");

            migrationBuilder.AlterColumn<string>(
                name: "NOTIF_NUMBER",
                table: "SapNotifications",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "ID",
                table: "SapNotifications",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SapNotifications",
                table: "SapNotifications",
                column: "ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SapNotifications",
                table: "SapNotifications");

            migrationBuilder.DropColumn(
                name: "ID",
                table: "SapNotifications");

            migrationBuilder.AlterColumn<string>(
                name: "NOTIF_NUMBER",
                table: "SapNotifications",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SapNotifications",
                table: "SapNotifications",
                column: "NOTIF_NUMBER");
        }
    }
}
