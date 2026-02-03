using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class six : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "typeSport",
                table: "Evenements",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "typeSport",
                table: "Evenements");
        }
    }
}
