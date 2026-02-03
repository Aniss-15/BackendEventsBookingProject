using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class SecondCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementIdÉvénement",
                table: "Lieux");

            migrationBuilder.DropIndex(
                name: "IX_Lieux_EvenementIdÉvénement",
                table: "Lieux");

            migrationBuilder.DropColumn(
                name: "EvenementIdÉvénement",
                table: "Lieux");

            migrationBuilder.AddColumn<int>(
                name: "EvenementId",
                table: "Lieux",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Lieux_EvenementId",
                table: "Lieux",
                column: "EvenementId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux",
                column: "EvenementId",
                principalTable: "Evenements",
                principalColumn: "IdÉvénement",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux");

            migrationBuilder.DropIndex(
                name: "IX_Lieux_EvenementId",
                table: "Lieux");

            migrationBuilder.DropColumn(
                name: "EvenementId",
                table: "Lieux");

            migrationBuilder.AddColumn<int>(
                name: "EvenementIdÉvénement",
                table: "Lieux",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lieux_EvenementIdÉvénement",
                table: "Lieux",
                column: "EvenementIdÉvénement");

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
