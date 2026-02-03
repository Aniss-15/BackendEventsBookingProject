using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class Four : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux");

            migrationBuilder.AlterColumn<int>(
                name: "EvenementId",
                table: "Lieux",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux",
                column: "EvenementId",
                principalTable: "Evenements",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux");

            migrationBuilder.AlterColumn<int>(
                name: "EvenementId",
                table: "Lieux",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Lieux_Evenements_EvenementId",
                table: "Lieux",
                column: "EvenementId",
                principalTable: "Evenements",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
