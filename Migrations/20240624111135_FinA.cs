using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class FinA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementIdEvent",
                table: "Lieux");

            migrationBuilder.RenameColumn(
                name: "EvenementIdEvent",
                table: "Lieux",
                newName: "IdEvent");

            migrationBuilder.RenameIndex(
                name: "IX_Lieux_EvenementIdEvent",
                table: "Lieux",
                newName: "IX_Lieux_IdEvent");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_IdEvent",
                table: "Lieux",
                column: "IdEvent",
                principalTable: "Evenements",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_IdEvent",
                table: "Lieux");

            migrationBuilder.RenameColumn(
                name: "IdEvent",
                table: "Lieux",
                newName: "EvenementIdEvent");

            migrationBuilder.RenameIndex(
                name: "IX_Lieux_IdEvent",
                table: "Lieux",
                newName: "IX_Lieux_EvenementIdEvent");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementIdEvent",
                table: "Lieux",
                column: "EvenementIdEvent",
                principalTable: "Evenements",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
