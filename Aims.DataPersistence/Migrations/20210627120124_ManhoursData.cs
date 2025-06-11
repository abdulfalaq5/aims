using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class ManhoursData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ManHours",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetType = table.Column<string>(maxLength: 50, nullable: false),
                    AssetSubType = table.Column<string>(maxLength: 50, nullable: true),
                    InspectionScope = table.Column<string>(maxLength: 350, nullable: false),
                    NumberOfCapacities = table.Column<int>(nullable: false),
                    Duration = table.Column<int>(nullable: false),
                    Work = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManHours", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManHours");
        }
    }
}
