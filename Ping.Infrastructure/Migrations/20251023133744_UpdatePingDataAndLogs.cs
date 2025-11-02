using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ping.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePingDataAndLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastCheckedOn",
                table: "PingsData",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastResponseTimeMs",
                table: "PingsData",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastCheckedOn",
                table: "PingsData");

            migrationBuilder.DropColumn(
                name: "LastResponseTimeMs",
                table: "PingsData");
        }
    }
}
