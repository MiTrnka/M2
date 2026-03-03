using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kCollectMobileClient.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HeaderPropertyMetadataCollection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProcessId = table.Column<int>(type: "INTEGER", nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PropertyName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeaderPropertyMetadataCollection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HeaderPropertyMetadataCollection_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemPropertyMetadataCollection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProcessId = table.Column<int>(type: "INTEGER", nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PropertyName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPropertyMetadataCollection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPropertyMetadataCollection_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SelectionPropertyMetadataCollection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SelectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PropertyName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelectionPropertyMetadataCollection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SelectionPropertyMetadataCollection_Selections_SelectionId",
                        column: x => x.SelectionId,
                        principalTable: "Selections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HeaderPropertyMetadataCollection_ProcessId",
                table: "HeaderPropertyMetadataCollection",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPropertyMetadataCollection_ProcessId",
                table: "ItemPropertyMetadataCollection",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_SelectionPropertyMetadataCollection_SelectionId",
                table: "SelectionPropertyMetadataCollection",
                column: "SelectionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HeaderPropertyMetadataCollection");

            migrationBuilder.DropTable(
                name: "ItemPropertyMetadataCollection");

            migrationBuilder.DropTable(
                name: "SelectionPropertyMetadataCollection");
        }
    }
}
