using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class thirdCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux");

            migrationBuilder.RenameColumn(
                name: "EvenementId",
                table: "Lieux",
                newName: "IdÉvénement");

            migrationBuilder.RenameIndex(
                name: "IX_Lieux_EvenementId",
                table: "Lieux",
                newName: "IX_Lieux_IdÉvénement");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_IdÉvénement",
                table: "Lieux",
                column: "IdÉvénement",
                principalTable: "Evenements",
                principalColumn: "IdÉvénement",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_IdÉvénement",
                table: "Lieux");

            migrationBuilder.RenameColumn(
                name: "IdÉvénement",
                table: "Lieux",
                newName: "EvenementId");

            migrationBuilder.RenameIndex(
                name: "IX_Lieux_IdÉvénement",
                table: "Lieux",
                newName: "IX_Lieux_EvenementId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux",
                column: "EvenementId",
                principalTable: "Evenements",
                principalColumn: "IdÉvénement",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
