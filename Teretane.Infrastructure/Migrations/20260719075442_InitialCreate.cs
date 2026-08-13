using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Teretane.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Teretane",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adresa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Grad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teretane", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clanovi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeretanaId = table.Column<int>(type: "int", nullable: false),
                    Ime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DatumRodjenja = table.Column<DateOnly>(type: "date", nullable: false),
                    DatumUclanjenja = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clanovi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clanovi_Teretane_TeretanaId",
                        column: x => x.TeretanaId,
                        principalTable: "Teretane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TipoviClanarina",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeretanaId = table.Column<int>(type: "int", nullable: false),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TrajanjeDana = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoviClanarina", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TipoviClanarina_Teretane_TeretanaId",
                        column: x => x.TeretanaId,
                        principalTable: "Teretane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Treninzi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeretanaId = table.Column<int>(type: "int", nullable: false),
                    ClanId = table.Column<int>(type: "int", nullable: false),
                    DatumVreme = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Treninzi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Treninzi_Clanovi_ClanId",
                        column: x => x.ClanId,
                        principalTable: "Clanovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Treninzi_Teretane_TeretanaId",
                        column: x => x.TeretanaId,
                        principalTable: "Teretane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clanarine",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeretanaId = table.Column<int>(type: "int", nullable: false),
                    ClanId = table.Column<int>(type: "int", nullable: false),
                    TipClanarineId = table.Column<int>(type: "int", nullable: false),
                    DatumPocetka = table.Column<DateOnly>(type: "date", nullable: false),
                    DatumIsteka = table.Column<DateOnly>(type: "date", nullable: false),
                    Placena = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clanarine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clanarine_Clanovi_ClanId",
                        column: x => x.ClanId,
                        principalTable: "Clanovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Clanarine_Teretane_TeretanaId",
                        column: x => x.TeretanaId,
                        principalTable: "Teretane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Clanarine_TipoviClanarina_TipClanarineId",
                        column: x => x.TipClanarineId,
                        principalTable: "TipoviClanarina",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clanarine_ClanId",
                table: "Clanarine",
                column: "ClanId");

            migrationBuilder.CreateIndex(
                name: "IX_Clanarine_TeretanaId",
                table: "Clanarine",
                column: "TeretanaId");

            migrationBuilder.CreateIndex(
                name: "IX_Clanarine_TipClanarineId",
                table: "Clanarine",
                column: "TipClanarineId");

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_TeretanaId_Email",
                table: "Clanovi",
                columns: new[] { "TeretanaId", "Email" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoviClanarina_TeretanaId",
                table: "TipoviClanarina",
                column: "TeretanaId");

            migrationBuilder.CreateIndex(
                name: "IX_Treninzi_ClanId",
                table: "Treninzi",
                column: "ClanId");

            migrationBuilder.CreateIndex(
                name: "IX_Treninzi_TeretanaId",
                table: "Treninzi",
                column: "TeretanaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Clanarine");

            migrationBuilder.DropTable(
                name: "Treninzi");

            migrationBuilder.DropTable(
                name: "TipoviClanarina");

            migrationBuilder.DropTable(
                name: "Clanovi");

            migrationBuilder.DropTable(
                name: "Teretane");
        }
    }
}
