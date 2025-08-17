using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finwe.Migrations
{
    /// <inheritdoc />
    public partial class migration2207 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MATCH_DECK_IDT_DECK_ENNEMY",
                table: "MATCH");

            migrationBuilder.DropIndex(
                name: "IX_MATCH_IDT_DECK_ENNEMY",
                table: "MATCH");

            migrationBuilder.RenameColumn(
                name: "IDT_DECK_ENNEMY",
                table: "MATCH",
                newName: "IsVictory");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsVictory",
                table: "MATCH",
                newName: "IDT_DECK_ENNEMY");

            migrationBuilder.CreateIndex(
                name: "IX_MATCH_IDT_DECK_ENNEMY",
                table: "MATCH",
                column: "IDT_DECK_ENNEMY");

            migrationBuilder.AddForeignKey(
                name: "FK_MATCH_DECK_IDT_DECK_ENNEMY",
                table: "MATCH",
                column: "IDT_DECK_ENNEMY",
                principalTable: "DECK",
                principalColumn: "IDT_DECK",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
