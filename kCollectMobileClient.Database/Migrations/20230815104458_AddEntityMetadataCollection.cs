using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kCollectMobileClient.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddEntityMetadataCollection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelectionPropertyMetadataCollection_Selections_SelectionId",
                table: "SelectionPropertyMetadataCollection");

            migrationBuilder.DropTable(
                name: "HeaderPropertyMetadataCollection");

            migrationBuilder.DropTable(
                name: "ItemPropertyMetadataCollection");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SelectionPropertyMetadataCollection",
                table: "SelectionPropertyMetadataCollection");

            migrationBuilder.RenameTable(
                name: "SelectionPropertyMetadataCollection",
                newName: "EntityPropertyMetadataCollection");

            migrationBuilder.RenameIndex(
                name: "IX_SelectionPropertyMetadataCollection_SelectionId",
                table: "EntityPropertyMetadataCollection",
                newName: "IX_EntityPropertyMetadataCollection_SelectionId");

            migrationBuilder.AlterColumn<int>(
                name: "SelectionId",
                table: "EntityPropertyMetadataCollection",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "EntityPropertyMetadataCollection",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "EntityPropertyMetadataCollection",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EntityPropertyMetadataCollection",
                table: "EntityPropertyMetadataCollection",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ISOCode = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EntityPropertyTranslation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EntityMetadataId = table.Column<int>(type: "INTEGER", nullable: true),
                    TranslationType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LanguageId = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityPropertyTranslation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntityPropertyTranslation_EntityPropertyMetadataCollection_EntityMetadataId",
                        column: x => x.EntityMetadataId,
                        principalTable: "EntityPropertyMetadataCollection",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EntityPropertyTranslation_Language_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Language",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyMetadataCollection_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection",
                column: "ItemPropertyMetadata_ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyMetadataCollection_ProcessId",
                table: "EntityPropertyMetadataCollection",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyTranslation_EntityMetadataId",
                table: "EntityPropertyTranslation",
                column: "EntityMetadataId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyTranslation_LanguageId",
                table: "EntityPropertyTranslation",
                column: "LanguageId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropTable(
                name: "EntityPropertyTranslation");

            migrationBuilder.DropTable(
                name: "Language");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EntityPropertyMetadataCollection",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropIndex(
                name: "IX_EntityPropertyMetadataCollection_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropIndex(
                name: "IX_EntityPropertyMetadataCollection_ProcessId",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropColumn(
                name: "ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "EntityPropertyMetadataCollection");

            migrationBuilder.RenameTable(
                name: "EntityPropertyMetadataCollection",
                newName: "SelectionPropertyMetadataCollection");

            migrationBuilder.RenameIndex(
                name: "IX_EntityPropertyMetadataCollection_SelectionId",
                table: "SelectionPropertyMetadataCollection",
                newName: "IX_SelectionPropertyMetadataCollection_SelectionId");

            migrationBuilder.AlterColumn<int>(
                name: "SelectionId",
                table: "SelectionPropertyMetadataCollection",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SelectionPropertyMetadataCollection",
                table: "SelectionPropertyMetadataCollection",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "HeaderPropertyMetadataCollection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProcessId = table.Column<int>(type: "INTEGER", nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    PropertyName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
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
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    PropertyName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_HeaderPropertyMetadataCollection_ProcessId",
                table: "HeaderPropertyMetadataCollection",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPropertyMetadataCollection_ProcessId",
                table: "ItemPropertyMetadataCollection",
                column: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_SelectionPropertyMetadataCollection_Selections_SelectionId",
                table: "SelectionPropertyMetadataCollection",
                column: "SelectionId",
                principalTable: "Selections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
