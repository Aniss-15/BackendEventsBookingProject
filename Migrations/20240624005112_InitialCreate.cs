using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GestionEvents.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "NumCIN",
                table: "users",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateTable(
                name: "Evenements",
                columns: table => new
                {
                    IdÉvénement = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TypeSport = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateÉvénement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evenements", x => x.IdÉvénement);
                });

            migrationBuilder.CreateTable(
                name: "Lieux",
                columns: table => new
                {
                    IdLieu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Emplacement = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EvenementIdÉvénement = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lieux", x => x.IdLieu);
                    table.ForeignKey(
                        name: "FK_Lieux_Evenements_EvenementIdÉvénement",
                        column: x => x.EvenementIdÉvénement,
                        principalTable: "Evenements",
                        principalColumn: "IdÉvénement",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lieux_EvenementIdÉvénement",
                table: "Lieux",
                column: "EvenementIdÉvénement");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Lieux");

            migrationBuilder.DropTable(
                name: "Evenements");

            migrationBuilder.AlterColumn<long>(
                name: "NumCIN",
                table: "users",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
