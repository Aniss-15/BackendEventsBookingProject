using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class lekhraaa : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sieges_Zones_IdZone",
                table: "Sieges");

            migrationBuilder.AddForeignKey(
                name: "FK_Sieges_Zones_IdZone",
                table: "Sieges",
                column: "IdZone",
                principalTable: "Zones",
                principalColumn: "IdZone",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sieges_Zones_IdZone",
                table: "Sieges");

            migrationBuilder.AddForeignKey(
                name: "FK_Sieges_Zones_IdZone",
                table: "Sieges",
                column: "IdZone",
                principalTable: "Zones",
                principalColumn: "IdZone",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
