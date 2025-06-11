using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class PsvInletOutletCols : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InletSize",
                table: "PSVComponents",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OutletSize",
                table: "PSVComponents",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RatedCapacity",
                table: "PSVComponents",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InletSize",
                table: "PSVComponents");

            migrationBuilder.DropColumn(
                name: "OutletSize",
                table: "PSVComponents");

            migrationBuilder.DropColumn(
                name: "RatedCapacity",
                table: "PSVComponents");
        }
    }
}
