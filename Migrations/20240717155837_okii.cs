using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class okii : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    IdRes = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idUser = table.Column<int>(type: "int", nullable: true),
                    ZoneID = table.Column<int>(type: "int", nullable: true),
                    SiegeID = table.Column<int>(type: "int", nullable: true),
                    EventID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.IdRes);
                    table.ForeignKey(
                        name: "FK_Reservations_Evenements_EventID",
                        column: x => x.EventID,
                        principalTable: "Evenements",
                        principalColumn: "IdEvent",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Sieges_SiegeID",
                        column: x => x.SiegeID,
                        principalTable: "Sieges",
                        principalColumn: "idSiege",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_users_idUser",
                        column: x => x.idUser,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Zones_ZoneID",
                        column: x => x.ZoneID,
                        principalTable: "Zones",
                        principalColumn: "IdZone",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_EventID",
                table: "Reservations",
                column: "EventID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_idUser",
                table: "Reservations",
                column: "idUser");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_SiegeID",
                table: "Reservations",
                column: "SiegeID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ZoneID",
                table: "Reservations",
                column: "ZoneID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservations");
        }
    }
}
