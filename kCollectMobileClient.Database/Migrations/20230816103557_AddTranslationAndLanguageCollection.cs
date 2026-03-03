using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kCollectMobileClient.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddTranslationAndLanguageCollection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyMetadataCollection_Processes_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyMetadataCollection_Processes_ProcessId",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyMetadataCollection_Selections_SelectionId",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyTranslation_EntityPropertyMetadataCollection_EntityMetadataId",
                table: "EntityPropertyTranslation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EntityPropertyTranslation",
                table: "EntityPropertyTranslation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EntityPropertyMetadataCollection",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.RenameTable(
                name: "EntityPropertyTranslation",
                newName: "EntityPropertyTranslations");

            migrationBuilder.RenameTable(
                name: "EntityPropertyMetadataCollection",
                newName: "EntityPropertyMetadata");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyTranslation_EntityMetadataId",
                table: "EntityPropertyTranslations",
                newName: "IX_EntityPropertyTranslations_EntityMetadataId");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyMetadataCollection_SelectionId",
                table: "EntityPropertyMetadata",
                newName: "IX_EntityPropertyMetadata_SelectionId");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyMetadataCollection_ProcessId",
                table: "EntityPropertyMetadata",
                newName: "IX_EntityPropertyMetadata_ProcessId");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyMetadataCollection_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadata",
                newName: "IX_EntityPropertyMetadata_ItemPropertyMetadata_ProcessId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EntityPropertyTranslations",
                table: "EntityPropertyTranslations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EntityPropertyMetadata",
                table: "EntityPropertyMetadata",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ISOCode = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyMetadata_Processes_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadata",
                column: "ItemPropertyMetadata_ProcessId",
                principalTable: "Processes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyMetadata_Processes_ProcessId",
                table: "EntityPropertyMetadata",
                column: "ProcessId",
                principalTable: "Processes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyMetadata_Selections_SelectionId",
                table: "EntityPropertyMetadata",
                column: "SelectionId",
                principalTable: "Selections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyTranslations_EntityPropertyMetadata_EntityMetadataId",
                table: "EntityPropertyTranslations",
                column: "EntityMetadataId",
                principalTable: "EntityPropertyMetadata",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyMetadata_Processes_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadata");

            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyMetadata_Processes_ProcessId",
                table: "EntityPropertyMetadata");

            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyMetadata_Selections_SelectionId",
                table: "EntityPropertyMetadata");

            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyTranslations_EntityPropertyMetadata_EntityMetadataId",
                table: "EntityPropertyTranslations");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EntityPropertyTranslations",
                table: "EntityPropertyTranslations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EntityPropertyMetadata",
                table: "EntityPropertyMetadata");

            migrationBuilder.RenameTable(
                name: "EntityPropertyTranslations",
                newName: "EntityPropertyTranslation");

            migrationBuilder.RenameTable(
                name: "EntityPropertyMetadata",
                newName: "EntityPropertyMetadataCollection");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyTranslations_EntityMetadataId",
                table: "EntityPropertyTranslation",
                newName: "IX_EntityPropertyTranslation_EntityMetadataId");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyMetadata_SelectionId",
                table: "EntityPropertyMetadataCollection",
                newName: "IX_EntityPropertyMetadataCollection_SelectionId");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection",
                newName: "IX_EntityPropertyMetadataCollection_ProcessId");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyMetadata_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection",
                newName: "IX_EntityPropertyMetadataCollection_ItemPropertyMetadata_ProcessId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EntityPropertyTranslation",
                table: "EntityPropertyTranslation",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EntityPropertyMetadataCollection",
                table: "EntityPropertyMetadataCollection",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyMetadataCollection_Processes_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection",
                column: "ItemPropertyMetadata_ProcessId",
                principalTable: "Processes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyMetadataCollection_Processes_ProcessId",
                table: "EntityPropertyMetadataCollection",
                column: "ProcessId",
                principalTable: "Processes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyMetadataCollection_Selections_SelectionId",
                table: "EntityPropertyMetadataCollection",
                column: "SelectionId",
                principalTable: "Selections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyTranslation_EntityPropertyMetadataCollection_EntityMetadataId",
                table: "EntityPropertyTranslation",
                column: "EntityMetadataId",
                principalTable: "EntityPropertyMetadataCollection",
                principalColumn: "Id");
        }
    }
}
