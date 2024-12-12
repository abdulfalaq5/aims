using Microsoft.EntityFrameworkCore.Migrations;

namespace Aims.DataPersistence
{
    public partial class AllowNullAreaId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ME_Components_Areas_AreaID",
                table: "ME_Components");

            migrationBuilder.AlterColumn<int>(
                name: "AreaID",
                table: "ME_Components",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ME_Components_Areas_AreaID",
                table: "ME_Components",
                column: "AreaID",
                principalTable: "Areas",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ME_Components_Areas_AreaID",
                table: "ME_Components");

            migrationBuilder.AlterColumn<int>(
                name: "AreaID",
                table: "ME_Components",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ME_Components_Areas_AreaID",
                table: "ME_Components",
                column: "AreaID",
                principalTable: "Areas",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
