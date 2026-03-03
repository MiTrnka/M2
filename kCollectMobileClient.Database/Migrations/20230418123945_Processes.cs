using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kCollectMobileClient.Database.Migrations
{
    /// <inheritdoc />
    public partial class Processes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "StateMachines",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "Headers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ProcessName",
                table: "Headers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StateMachineId",
                table: "Headers",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Processes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StateMachines_ProcessId",
                table: "StateMachines",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_ProcessId",
                table: "Headers",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_StateMachineId",
                table: "Headers",
                column: "StateMachineId");

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_Processes_ProcessId",
                table: "Headers",
                column: "ProcessId",
                principalTable: "Processes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Headers_StateMachines_StateMachineId",
                table: "Headers",
                column: "StateMachineId",
                principalTable: "StateMachines",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StateMachines_Processes_ProcessId",
                table: "StateMachines",
                column: "ProcessId",
                principalTable: "Processes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Headers_Processes_ProcessId",
                table: "Headers");

            migrationBuilder.DropForeignKey(
                name: "FK_Headers_StateMachines_StateMachineId",
                table: "Headers");

            migrationBuilder.DropForeignKey(
                name: "FK_StateMachines_Processes_ProcessId",
                table: "StateMachines");

            migrationBuilder.DropTable(
                name: "Processes");

            migrationBuilder.DropIndex(
                name: "IX_StateMachines_ProcessId",
                table: "StateMachines");

            migrationBuilder.DropIndex(
                name: "IX_Headers_ProcessId",
                table: "Headers");

            migrationBuilder.DropIndex(
                name: "IX_Headers_StateMachineId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "StateMachines");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "ProcessName",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "StateMachineId",
                table: "Headers");
        }
    }
}
