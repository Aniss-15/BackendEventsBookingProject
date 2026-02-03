using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class vvv : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Userid",
                table: "Reservations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Userid",
                table: "Reservations",
                column: "Userid");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_users_Userid",
                table: "Reservations",
                column: "Userid",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_users_Userid",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_Userid",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "Userid",
                table: "Reservations");
        }
    }
}
