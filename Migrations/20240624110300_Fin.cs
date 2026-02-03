using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class Fin : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementIdÉvénement",
                table: "Lieux");

            migrationBuilder.RenameColumn(
                name: "EvenementIdÉvénement",
                table: "Lieux",
                newName: "EvenementIdEvent");

            migrationBuilder.RenameIndex(
                name: "IX_Lieux_EvenementIdÉvénement",
                table: "Lieux",
                newName: "IX_Lieux_EvenementIdEvent");

            migrationBuilder.RenameColumn(
                name: "IdÉvénement",
                table: "Evenements",
                newName: "IdEvent");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementIdEvent",
                table: "Lieux",
                column: "EvenementIdEvent",
                principalTable: "Evenements",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementIdEvent",
                table: "Lieux");

            migrationBuilder.RenameColumn(
                name: "EvenementIdEvent",
                table: "Lieux",
                newName: "EvenementIdÉvénement");

            migrationBuilder.RenameIndex(
                name: "IX_Lieux_EvenementIdEvent",
                table: "Lieux",
                newName: "IX_Lieux_EvenementIdÉvénement");

            migrationBuilder.RenameColumn(
                name: "IdEvent",
                table: "Evenements",
                newName: "IdÉvénement");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementIdÉvénement",
                table: "Lieux",
                column: "EvenementIdÉvénement",
                principalTable: "Evenements",
                principalColumn: "IdÉvénement",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
