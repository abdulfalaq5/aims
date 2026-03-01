using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aims.DataPersistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConsequenceAreaToMechanicalComponent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ConsequenceArea",
                table: "MechanicalComponents",
                type: "decimal(12,3)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConsequenceArea",
                table: "MechanicalComponents");
        }
    }
}
