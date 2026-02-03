using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class third : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Events_EvenementId",
                table: "Lieux");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Events",
                table: "Events");

            migrationBuilder.RenameTable(
                name: "Events",
                newName: "Evenements");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Evenements",
                table: "Evenements",
                column: "IdEvent");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux",
                column: "EvenementId",
                principalTable: "Evenements",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Evenements",
                table: "Evenements");

            migrationBuilder.RenameTable(
                name: "Evenements",
                newName: "Events");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Events",
                table: "Events",
                column: "IdEvent");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Events_EvenementId",
                table: "Lieux",
                column: "EvenementId",
                principalTable: "Events",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
