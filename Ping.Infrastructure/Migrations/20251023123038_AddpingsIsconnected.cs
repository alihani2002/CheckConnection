using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ping.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddpingsIsconnected : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsConnected",
                table: "PingsData",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsConnected",
                table: "PingsData");
        }
    }
}
