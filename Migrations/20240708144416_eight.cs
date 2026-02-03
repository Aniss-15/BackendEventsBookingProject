using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class eight : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Zones_Lieux_Idlieu",
                table: "Zones");

            migrationBuilder.AddForeignKey(
                name: "FK_Zones_Lieux_Idlieu",
                table: "Zones",
                column: "Idlieu",
                principalTable: "Lieux",
                principalColumn: "Idlieu",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Zones_Lieux_Idlieu",
                table: "Zones");

            migrationBuilder.AddForeignKey(
                name: "FK_Zones_Lieux_Idlieu",
                table: "Zones",
                column: "Idlieu",
                principalTable: "Lieux",
                principalColumn: "Idlieu",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
