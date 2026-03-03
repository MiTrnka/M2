using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kCollectMobileClient.Database.Migrations
{
    /// <inheritdoc />
    public partial class RemoveXMLStateMachineTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BinaryData");

            migrationBuilder.DropTable(
                name: "EntityPropertyTranslations");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "SelectionItems");

            migrationBuilder.DropTable(
                name: "EntityPropertyMetadata");

            migrationBuilder.DropTable(
                name: "Headers");

            migrationBuilder.DropTable(
                name: "Selections");

            migrationBuilder.DropTable(
                name: "StateMachines");

            migrationBuilder.DropTable(
                name: "Processes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "Selections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Selections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StateMachines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProcessId = table.Column<int>(type: "INTEGER", nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StateMachineXmlContent = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StateMachines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StateMachines_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EntityPropertyMetadata",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Discriminator = table.Column<string>(type: "TEXT", maxLength: 34, nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    PropertyName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ProcessId = table.Column<int>(type: "INTEGER", nullable: true),
                    ItemPropertyMetadata_ProcessId = table.Column<int>(type: "INTEGER", nullable: true),
                    SelectionId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityPropertyMetadata", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntityPropertyMetadata_Processes_ItemPropertyMetadata_ProcessId",
                        column: x => x.ItemPropertyMetadata_ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntityPropertyMetadata_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntityPropertyMetadata_Selections_SelectionId",
                        column: x => x.SelectionId,
                        principalTable: "Selections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SelectionItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SelectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateTime1 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DateTime2 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Decimal1 = table.Column<decimal>(type: "TEXT", nullable: true),
                    Decimal2 = table.Column<decimal>(type: "TEXT", nullable: true),
                    Int1 = table.Column<int>(type: "INTEGER", nullable: true),
                    Int2 = table.Column<int>(type: "INTEGER", nullable: true),
                    Int3 = table.Column<int>(type: "INTEGER", nullable: true),
                    Int4 = table.Column<int>(type: "INTEGER", nullable: true),
                    Text1 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text2 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text3 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text4 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelectionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SelectionItems_Selections_SelectionId",
                        column: x => x.SelectionId,
                        principalTable: "Selections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Headers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProcessId = table.Column<int>(type: "INTEGER", nullable: false),
                    StateMachineId = table.Column<int>(type: "INTEGER", nullable: true),
                    DateCompleted = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DateTime1 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DateTime2 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Decimal1 = table.Column<decimal>(type: "TEXT", nullable: true),
                    Int1 = table.Column<int>(type: "INTEGER", nullable: true),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    ProcessName = table.Column<string>(type: "TEXT", nullable: true),
                    SelectionItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    SyncId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Text1 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text2 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text3 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text4 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text5 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text6 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Type = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Headers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Headers_Processes_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "Processes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Headers_StateMachines_StateMachineId",
                        column: x => x.StateMachineId,
                        principalTable: "StateMachines",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EntityPropertyTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EntityMetadataId = table.Column<int>(type: "INTEGER", nullable: true),
                    LanguageCode = table.Column<string>(type: "TEXT", nullable: false),
                    LanguageId = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityPropertyTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntityPropertyTranslations_EntityPropertyMetadata_EntityMetadataId",
                        column: x => x.EntityMetadataId,
                        principalTable: "EntityPropertyMetadata",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HeaderId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DateTime1 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DateTime2 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Decimal1 = table.Column<decimal>(type: "TEXT", nullable: true),
                    Decimal2 = table.Column<decimal>(type: "TEXT", nullable: true),
                    Int1 = table.Column<int>(type: "INTEGER", nullable: true),
                    Int2 = table.Column<int>(type: "INTEGER", nullable: true),
                    SelectionItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    SyncId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Text1 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text2 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text3 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text4 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text5 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text6 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Type = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_Headers_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "Headers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BinaryData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Data = table.Column<byte[]>(type: "BLOB", nullable: true),
                    DataType = table.Column<int>(type: "INTEGER", nullable: false),
                    FileId = table.Column<int>(type: "INTEGER", nullable: true),
                    HeaderId = table.Column<int>(type: "INTEGER", nullable: true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    SelectionItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    ThumbnailData = table.Column<byte[]>(type: "BLOB", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BinaryData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BinaryData_Headers_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "Headers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BinaryData_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BinaryData_SelectionItems_SelectionItemId",
                        column: x => x.SelectionItemId,
                        principalTable: "SelectionItems",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BinaryData_HeaderId",
                table: "BinaryData",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_BinaryData_ItemId",
                table: "BinaryData",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BinaryData_SelectionItemId",
                table: "BinaryData",
                column: "SelectionItemId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyMetadata_ItemPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadata",
                column: "ItemPropertyMetadata_ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyMetadata_ProcessId",
                table: "EntityPropertyMetadata",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyMetadata_SelectionId",
                table: "EntityPropertyMetadata",
                column: "SelectionId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyTranslations_EntityMetadataId",
                table: "EntityPropertyTranslations",
                column: "EntityMetadataId");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_ProcessId",
                table: "Headers",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_StateMachineId",
                table: "Headers",
                column: "StateMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_HeaderId",
                table: "Items",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_SelectionItems_SelectionId",
                table: "SelectionItems",
                column: "SelectionId");

            migrationBuilder.CreateIndex(
                name: "IX_StateMachines_ProcessId",
                table: "StateMachines",
                column: "ProcessId");
        }
    }
}
