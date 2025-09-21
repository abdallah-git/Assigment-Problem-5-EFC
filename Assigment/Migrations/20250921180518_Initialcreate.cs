using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assigment.Migrations
{
    /// <inheritdoc />
    public partial class Initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Instruments",
                columns: table => new
                {
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instruments", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "Musicians",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ph_Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musicians", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Songs",
                columns: table => new
                {
                    Tittle = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Songs", x => x.Tittle);
                });

            migrationBuilder.CreateTable(
                name: "Albums",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tittle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Mus_Id = table.Column<int>(type: "int", nullable: false),
                    MusicianId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Albums", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Albums_Musicians_MusicianId",
                        column: x => x.MusicianId,
                        principalTable: "Musicians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusicianInstruments",
                columns: table => new
                {
                    Mus_Id = table.Column<int>(type: "int", nullable: false),
                    Inst_Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MusicianId = table.Column<int>(type: "int", nullable: false),
                    InstrumentName = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicianInstruments", x => new { x.Mus_Id, x.Inst_Name });
                    table.ForeignKey(
                        name: "FK_MusicianInstruments_Instruments_InstrumentName",
                        column: x => x.InstrumentName,
                        principalTable: "Instruments",
                        principalColumn: "Name");
                    table.ForeignKey(
                        name: "FK_MusicianInstruments_Musicians_MusicianId",
                        column: x => x.MusicianId,
                        principalTable: "Musicians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusicianSongs",
                columns: table => new
                {
                    Mus_Id = table.Column<int>(type: "int", nullable: false),
                    Song_Tittle = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MusicianId = table.Column<int>(type: "int", nullable: false),
                    SongTittle = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicianSongs", x => new { x.Mus_Id, x.Song_Tittle });
                    table.ForeignKey(
                        name: "FK_MusicianSongs_Musicians_MusicianId",
                        column: x => x.MusicianId,
                        principalTable: "Musicians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MusicianSongs_Songs_SongTittle",
                        column: x => x.SongTittle,
                        principalTable: "Songs",
                        principalColumn: "Tittle",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlbumSongs",
                columns: table => new
                {
                    Song_Title = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Album_Id = table.Column<int>(type: "int", nullable: false),
                    AlbumId = table.Column<int>(type: "int", nullable: false),
                    SongTittle = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlbumSongs", x => x.Song_Title);
                    table.ForeignKey(
                        name: "FK_AlbumSongs_Albums_AlbumId",
                        column: x => x.AlbumId,
                        principalTable: "Albums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlbumSongs_Songs_SongTittle",
                        column: x => x.SongTittle,
                        principalTable: "Songs",
                        principalColumn: "Tittle",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Albums_MusicianId",
                table: "Albums",
                column: "MusicianId");

            migrationBuilder.CreateIndex(
                name: "IX_AlbumSongs_AlbumId",
                table: "AlbumSongs",
                column: "AlbumId");

            migrationBuilder.CreateIndex(
                name: "IX_AlbumSongs_SongTittle",
                table: "AlbumSongs",
                column: "SongTittle");

            migrationBuilder.CreateIndex(
                name: "IX_MusicianInstruments_InstrumentName",
                table: "MusicianInstruments",
                column: "InstrumentName");

            migrationBuilder.CreateIndex(
                name: "IX_MusicianInstruments_MusicianId",
                table: "MusicianInstruments",
                column: "MusicianId");

            migrationBuilder.CreateIndex(
                name: "IX_MusicianSongs_MusicianId",
                table: "MusicianSongs",
                column: "MusicianId");

            migrationBuilder.CreateIndex(
                name: "IX_MusicianSongs_SongTittle",
                table: "MusicianSongs",
                column: "SongTittle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlbumSongs");

            migrationBuilder.DropTable(
                name: "MusicianInstruments");

            migrationBuilder.DropTable(
                name: "MusicianSongs");

            migrationBuilder.DropTable(
                name: "Albums");

            migrationBuilder.DropTable(
                name: "Instruments");

            migrationBuilder.DropTable(
                name: "Songs");

            migrationBuilder.DropTable(
                name: "Musicians");
        }
    }
}
