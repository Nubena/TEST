using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finwe.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SCRAPING_PARAMETER_IDT_GAME",
                table: "SCRAPING_PARAMETER");

            migrationBuilder.CreateIndex(
                name: "IX_SCRAPING_PARAMETER_IDT_GAME_TYPE",
                table: "SCRAPING_PARAMETER",
                columns: new[] { "IDT_GAME", "TYPE" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SCRAPING_PARAMETER_IDT_GAME_TYPE",
                table: "SCRAPING_PARAMETER");

            migrationBuilder.CreateIndex(
                name: "IX_SCRAPING_PARAMETER_IDT_GAME",
                table: "SCRAPING_PARAMETER",
                column: "IDT_GAME",
                unique: true);
        }
    }
}
