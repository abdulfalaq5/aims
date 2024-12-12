using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class RcmTaskListTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RcmTaskLists");

            migrationBuilder.CreateTable(
                name: "RCMMaintenanceTaskLists",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PMTask = table.Column<string>(maxLength: 350, nullable: true),
                    IntervalReliabilityBased = table.Column<string>(maxLength: 350, nullable: true),
                    Code = table.Column<string>(maxLength: 50, nullable: true),
                    EquiptmentType = table.Column<string>(maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RCMMaintenanceTaskLists", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "RCMRecertificationTaskLists",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(maxLength: 50, nullable: true),
                    EquiptmentType = table.Column<string>(maxLength: 250, nullable: true),
                    Activities = table.Column<string>(type: "TEXT", nullable: true),
                    VerifiedDocument = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RCMRecertificationTaskLists", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RCMMaintenanceTaskLists");

            migrationBuilder.DropTable(
                name: "RCMRecertificationTaskLists");

            migrationBuilder.CreateTable(
                name: "RcmTaskLists",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Activities = table.Column<string>(type: "TEXT", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EquiptmentType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IntervalReliabilityBased = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    VerifiedDocument = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RcmTaskLists", x => x.ID);
                });
        }
    }
}
