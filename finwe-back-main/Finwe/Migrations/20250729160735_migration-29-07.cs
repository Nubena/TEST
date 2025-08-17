using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finwe.Migrations
{
    /// <inheritdoc />
    public partial class migration2907 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IS_ADMIN",
                table: "USER",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IS_ADMIN",
                table: "USER");
        }
    }
}
