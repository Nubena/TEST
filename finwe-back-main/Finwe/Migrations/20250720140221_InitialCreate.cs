using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finwe.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GAME",
                columns: table => new
                {
                    IDT_GAME = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NAME = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    HAS_HEROES = table.Column<bool>(type: "INTEGER", nullable: false),
                    HAS_FACTIONS = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GAME", x => x.IDT_GAME);
                });

            migrationBuilder.CreateTable(
                name: "USER",
                columns: table => new
                {
                    IDT_USER = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    USERNAME = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    PASSWORD_HASH = table.Column<byte[]>(type: "BLOB", nullable: false),
                    PASSWORD_SALT = table.Column<byte[]>(type: "BLOB", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER", x => x.IDT_USER);
                });

            migrationBuilder.CreateTable(
                name: "FACTION",
                columns: table => new
                {
                    IDT_FACTION = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IDT_GAME = table.Column<int>(type: "INTEGER", nullable: false),
                    NAME = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IMAGE_LINK = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FACTION", x => x.IDT_FACTION);
                    table.ForeignKey(
                        name: "FK_FACTION_GAME_IDT_GAME",
                        column: x => x.IDT_GAME,
                        principalTable: "GAME",
                        principalColumn: "IDT_GAME",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SCRAPING_PARAMETER",
                columns: table => new
                {
                    IDT_SCRAPING_HERO_PARAMETER = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IDT_GAME = table.Column<int>(type: "INTEGER", nullable: false),
                    SCRAPING_URL = table.Column<string>(type: "TEXT", nullable: false),
                    NAME_NODE = table.Column<string>(type: "TEXT", nullable: false),
                    IMAGE_URL_NODE = table.Column<string>(type: "TEXT", nullable: false),
                    TYPE = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SCRAPING_PARAMETER", x => x.IDT_SCRAPING_HERO_PARAMETER);
                    table.ForeignKey(
                        name: "FK_SCRAPING_PARAMETER_GAME_IDT_GAME",
                        column: x => x.IDT_GAME,
                        principalTable: "GAME",
                        principalColumn: "IDT_GAME",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HERO",
                columns: table => new
                {
                    IDT_HERO = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IDT_GAME = table.Column<int>(type: "INTEGER", nullable: false),
                    IDT_FACTION = table.Column<int>(type: "INTEGER", nullable: true),
                    NAME = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IMAGE_LINK = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HERO", x => x.IDT_HERO);
                    table.ForeignKey(
                        name: "FK_HERO_FACTION_IDT_FACTION",
                        column: x => x.IDT_FACTION,
                        principalTable: "FACTION",
                        principalColumn: "IDT_FACTION");
                    table.ForeignKey(
                        name: "FK_HERO_GAME_IDT_GAME",
                        column: x => x.IDT_GAME,
                        principalTable: "GAME",
                        principalColumn: "IDT_GAME",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DECK",
                columns: table => new
                {
                    IDT_DECK = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IDT_HERO = table.Column<int>(type: "INTEGER", nullable: false),
                    IDT_USER = table.Column<int>(type: "INTEGER", nullable: false),
                    NAME = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DECK", x => x.IDT_DECK);
                    table.ForeignKey(
                        name: "FK_DECK_HERO_IDT_HERO",
                        column: x => x.IDT_HERO,
                        principalTable: "HERO",
                        principalColumn: "IDT_HERO",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DECK_USER_IDT_USER",
                        column: x => x.IDT_USER,
                        principalTable: "USER",
                        principalColumn: "IDT_USER",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MATCH",
                columns: table => new
                {
                    IDT_MATCH = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IDT_DECK = table.Column<int>(type: "INTEGER", nullable: false),
                    IDT_DECK_ENNEMY = table.Column<int>(type: "INTEGER", nullable: false),
                    NOTES = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MATCH", x => x.IDT_MATCH);
                    table.ForeignKey(
                        name: "FK_MATCH_DECK_IDT_DECK",
                        column: x => x.IDT_DECK,
                        principalTable: "DECK",
                        principalColumn: "IDT_DECK",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MATCH_DECK_IDT_DECK_ENNEMY",
                        column: x => x.IDT_DECK_ENNEMY,
                        principalTable: "DECK",
                        principalColumn: "IDT_DECK",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DECK_IDT_HERO",
                table: "DECK",
                column: "IDT_HERO");

            migrationBuilder.CreateIndex(
                name: "IX_DECK_IDT_USER",
                table: "DECK",
                column: "IDT_USER");

            migrationBuilder.CreateIndex(
                name: "IX_DECK_NAME_IDT_USER",
                table: "DECK",
                columns: new[] { "NAME", "IDT_USER" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FACTION_IDT_GAME",
                table: "FACTION",
                column: "IDT_GAME");

            migrationBuilder.CreateIndex(
                name: "IX_FACTION_NAME_IDT_GAME",
                table: "FACTION",
                columns: new[] { "NAME", "IDT_GAME" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GAME_NAME",
                table: "GAME",
                column: "NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HERO_IDT_FACTION",
                table: "HERO",
                column: "IDT_FACTION");

            migrationBuilder.CreateIndex(
                name: "IX_HERO_IDT_GAME",
                table: "HERO",
                column: "IDT_GAME");

            migrationBuilder.CreateIndex(
                name: "IX_HERO_NAME_IDT_GAME",
                table: "HERO",
                columns: new[] { "NAME", "IDT_GAME" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MATCH_IDT_DECK",
                table: "MATCH",
                column: "IDT_DECK");

            migrationBuilder.CreateIndex(
                name: "IX_MATCH_IDT_DECK_ENNEMY",
                table: "MATCH",
                column: "IDT_DECK_ENNEMY");

            migrationBuilder.CreateIndex(
                name: "IX_SCRAPING_PARAMETER_IDT_GAME",
                table: "SCRAPING_PARAMETER",
                column: "IDT_GAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_USER_USERNAME",
                table: "USER",
                column: "USERNAME",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MATCH");

            migrationBuilder.DropTable(
                name: "SCRAPING_PARAMETER");

            migrationBuilder.DropTable(
                name: "DECK");

            migrationBuilder.DropTable(
                name: "HERO");

            migrationBuilder.DropTable(
                name: "USER");

            migrationBuilder.DropTable(
                name: "FACTION");

            migrationBuilder.DropTable(
                name: "GAME");
        }
    }
}
