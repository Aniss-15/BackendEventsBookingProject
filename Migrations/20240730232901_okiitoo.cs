using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class okiitoo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_users_idUser",
                table: "Reservations");

            migrationBuilder.RenameColumn(
                name: "idUser",
                table: "Reservations",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_Reservations_idUser",
                table: "Reservations",
                newName: "IX_Reservations_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_users_id",
                table: "Reservations",
                column: "id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_users_id",
                table: "Reservations");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Reservations",
                newName: "idUser");

            migrationBuilder.RenameIndex(
                name: "IX_Reservations_id",
                table: "Reservations",
                newName: "IX_Reservations_idUser");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_users_idUser",
                table: "Reservations",
                column: "idUser",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
