using Microsoft.EntityFrameworkCore.Migrations;

namespace HCML.Data.Migrations
{
    public partial class SapNotifications : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_SyncOperations_SyncOperationID",
                table: "WorkOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkOrders",
                table: "WorkOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SyncOperations",
                table: "SyncOperations");

            migrationBuilder.RenameTable(
                name: "WorkOrders",
                newName: "SapWorkOrders");

            migrationBuilder.RenameTable(
                name: "SyncOperations",
                newName: "SapSyncOperations");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_SyncOperationID",
                table: "SapWorkOrders",
                newName: "IX_SapWorkOrders_SyncOperationID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SapWorkOrders",
                table: "SapWorkOrders",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SapSyncOperations",
                table: "SapSyncOperations",
                column: "ID");

            migrationBuilder.CreateTable(
                name: "SapNotifications",
                columns: table => new
                {
                    NOTIF_NUMBER = table.Column<string>(nullable: false),
                    SyncOperationID = table.Column<int>(nullable: false),
                    NOTIF_DESCRIPTION = table.Column<string>(maxLength: 250, nullable: true),
                    NOTIF_SYSTEM_STATUS = table.Column<string>(maxLength: 100, nullable: true),
                    NOTIF_USER_STATUS = table.Column<string>(maxLength: 100, nullable: true),
                    FUNCTIONAL_LOCATION = table.Column<string>(maxLength: 100, nullable: true),
                    FUNCTLOC_DESCRP = table.Column<string>(maxLength: 250, nullable: true),
                    EQUIPMENT = table.Column<string>(maxLength: 100, nullable: true),
                    EQUIPMENT_DESCRP = table.Column<string>(maxLength: 250, nullable: true),
                    ORDER_NUMBER = table.Column<string>(maxLength: 100, nullable: true),
                    ORDER_TYPE = table.Column<string>(maxLength: 100, nullable: true),
                    ORDER_DESCRIPTION = table.Column<string>(maxLength: 250, nullable: true),
                    PM_ACT_TYPE = table.Column<string>(maxLength: 20, nullable: true),
                    ORDER_START_DATE = table.Column<string>(maxLength: 20, nullable: true),
                    ORDER_START_TIME = table.Column<string>(maxLength: 20, nullable: true),
                    ORDER_FINISH_DATE = table.Column<string>(maxLength: 20, nullable: true),
                    ORDER_FINISH_TIME = table.Column<string>(maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SapNotifications", x => x.NOTIF_NUMBER);
                    table.ForeignKey(
                        name: "FK_SapNotifications_SapSyncOperations_SyncOperationID",
                        column: x => x.SyncOperationID,
                        principalTable: "SapSyncOperations",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SapNotifications_SyncOperationID",
                table: "SapNotifications",
                column: "SyncOperationID");

            migrationBuilder.AddForeignKey(
                name: "FK_SapWorkOrders_SapSyncOperations_SyncOperationID",
                table: "SapWorkOrders",
                column: "SyncOperationID",
                principalTable: "SapSyncOperations",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SapWorkOrders_SapSyncOperations_SyncOperationID",
                table: "SapWorkOrders");

            migrationBuilder.DropTable(
                name: "SapNotifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SapWorkOrders",
                table: "SapWorkOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SapSyncOperations",
                table: "SapSyncOperations");

            migrationBuilder.RenameTable(
                name: "SapWorkOrders",
                newName: "WorkOrders");

            migrationBuilder.RenameTable(
                name: "SapSyncOperations",
                newName: "SyncOperations");

            migrationBuilder.RenameIndex(
                name: "IX_SapWorkOrders_SyncOperationID",
                table: "WorkOrders",
                newName: "IX_WorkOrders_SyncOperationID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkOrders",
                table: "WorkOrders",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SyncOperations",
                table: "SyncOperations",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_SyncOperations_SyncOperationID",
                table: "WorkOrders",
                column: "SyncOperationID",
                principalTable: "SyncOperations",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
