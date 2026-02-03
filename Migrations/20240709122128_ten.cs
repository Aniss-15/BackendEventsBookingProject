using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class ten : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sieges",
                columns: table => new
                {
                    idSiege = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numeroSiegeJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    occupeee = table.Column<bool>(type: "bit", nullable: false),
                    IdZone = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sieges", x => x.idSiege);
                    table.ForeignKey(
                        name: "FK_Sieges_Zones_IdZone",
                        column: x => x.IdZone,
                        principalTable: "Zones",
                        principalColumn: "IdZone",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sieges_IdZone",
                table: "Sieges",
                column: "IdZone");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sieges");
        }
    }
}
