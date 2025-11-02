using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ping.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPortToPingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Port",
                table: "PingsData",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Port",
                table: "PingsData");
        }
    }
}
