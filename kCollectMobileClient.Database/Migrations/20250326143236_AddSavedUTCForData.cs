using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kCollectMobileClient.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddSavedUTCForData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SavedUTC",
                table: "Data",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SavedUTC",
                table: "Data");
        }
    }
}
