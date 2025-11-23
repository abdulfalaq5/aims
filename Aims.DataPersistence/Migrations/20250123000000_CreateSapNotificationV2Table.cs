using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class CreateSapNotificationV2Table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SapNotificationV2",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SyncOperationID = table.Column<int>(nullable: false),
                    Id = table.Column<string>(maxLength: 50, nullable: true),
                    Message = table.Column<string>(maxLength: 100, nullable: true),
                    Order = table.Column<string>(maxLength: 100, nullable: true),
                    Type = table.Column<string>(maxLength: 50, nullable: true),
                    FunctionalLocation = table.Column<string>(maxLength: 100, nullable: true),
                    RefDate = table.Column<string>(maxLength: 50, nullable: true),
                    MnWkCtr = table.Column<string>(maxLength: 100, nullable: true),
                    Description = table.Column<string>(maxLength: 500, nullable: true),
                    FunctLocDescrip = table.Column<string>(maxLength: 500, nullable: true),
                    EnteredBy = table.Column<string>(maxLength: 100, nullable: true),
                    SystemStatus = table.Column<string>(maxLength: 200, nullable: true),
                    UserStatus = table.Column<string>(maxLength: 100, nullable: true),
                    MAT = table.Column<string>(maxLength: 50, nullable: true),
                    BscStart = table.Column<string>(maxLength: 50, nullable: true),
                    ActStart = table.Column<string>(maxLength: 50, nullable: true),
                    BasicFin = table.Column<string>(maxLength: 50, nullable: true),
                    ActualEnd = table.Column<string>(maxLength: 50, nullable: true),
                    ActStartTime = table.Column<string>(maxLength: 50, nullable: true),
                    ActFinish = table.Column<string>(maxLength: 50, nullable: true),
                    Priority = table.Column<string>(maxLength: 50, nullable: true),
                    Equipment = table.Column<string>(maxLength: 100, nullable: true),
                    FailureMode = table.Column<string>(maxLength: 100, nullable: true),
                    FailureModeDesc = table.Column<string>(maxLength: 500, nullable: true),
                    FailureDetail = table.Column<string>(maxLength: 100, nullable: true),
                    FailureDetailDesc = table.Column<string>(maxLength: 500, nullable: true),
                    FailureCause = table.Column<string>(maxLength: 100, nullable: true),
                    FailureCauseDesc = table.Column<string>(maxLength: 500, nullable: true),
                    AssetClass = table.Column<string>(maxLength: 100, nullable: true),
                    AssetReplacedRepair = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SapNotificationV2", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SapNotificationV2_SapSyncOperations_SyncOperationID",
                        column: x => x.SyncOperationID,
                        principalTable: "SapSyncOperations",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SapNotificationV2_SyncOperationID",
                table: "SapNotificationV2",
                column: "SyncOperationID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SapNotificationV2");
        }
    }
}

