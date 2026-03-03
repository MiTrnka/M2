using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kCollectMobileClient.Database.Migrations
{
    /// <inheritdoc />
    public partial class EditMetadataTranslation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityPropertyTranslation_Language_LanguageId",
                table: "EntityPropertyTranslation");

            migrationBuilder.DropTable(
                name: "Language");

            migrationBuilder.DropIndex(
                name: "IX_EntityPropertyTranslation_LanguageId",
                table: "EntityPropertyTranslation");

            migrationBuilder.DropColumn(
                name: "TranslationType",
                table: "EntityPropertyTranslation");

            migrationBuilder.AddColumn<string>(
                name: "LanguageCode",
                table: "EntityPropertyTranslation",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LanguageCode",
                table: "EntityPropertyTranslation");

            migrationBuilder.AddColumn<string>(
                name: "TranslationType",
                table: "EntityPropertyTranslation",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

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

            migrationBuilder.CreateIndex(
                name: "IX_EntityPropertyTranslation_LanguageId",
                table: "EntityPropertyTranslation",
                column: "LanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityPropertyTranslation_Language_LanguageId",
                table: "EntityPropertyTranslation",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
