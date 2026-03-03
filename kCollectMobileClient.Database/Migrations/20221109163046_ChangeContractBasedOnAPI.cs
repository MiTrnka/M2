using Microsoft.EntityFrameworkCore.Migrations;

namespace kCollectMobileClient.Database.Migrations
{
    public partial class ChangeContractBasedOnAPI : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StateMachines",
                table: "StateMachines");

            migrationBuilder.RenameColumn(
                name: "IdItem",
                table: "BinaryData",
                newName: "SelectionItemId");

            migrationBuilder.RenameColumn(
                name: "IdHeader",
                table: "BinaryData",
                newName: "ItemId");

            migrationBuilder.RenameColumn(
                name: "IdFile",
                table: "BinaryData",
                newName: "HeaderId");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "StateMachines",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "StateMachines",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Items",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<string>(
                name: "Text6",
                table: "Items",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text5",
                table: "Items",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text4",
                table: "Items",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text3",
                table: "Items",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text2",
                table: "Items",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text1",
                table: "Items",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "Int2",
                table: "Items",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "Int1",
                table: "Items",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<decimal>(
                name: "Decimal2",
                table: "Items",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<decimal>(
                name: "Decimal1",
                table: "Items",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AddColumn<int>(
                name: "SelectionItemId",
                table: "Items",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Headers",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<string>(
                name: "Text6",
                table: "Headers",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text5",
                table: "Headers",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text4",
                table: "Headers",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text3",
                table: "Headers",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text2",
                table: "Headers",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Text1",
                table: "Headers",
                type: "TEXT",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "Int1",
                table: "Headers",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<decimal>(
                name: "Decimal1",
                table: "Headers",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AddColumn<int>(
                name: "SelectionItemId",
                table: "Headers",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<byte[]>(
                name: "Data",
                table: "BinaryData",
                type: "BLOB",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "BLOB");

            migrationBuilder.AddColumn<int>(
                name: "FileId",
                table: "BinaryData",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "ThumbnailData",
                table: "BinaryData",
                type: "BLOB",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StateMachines",
                table: "StateMachines",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Selections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Selections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SelectionItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text1 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text2 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text3 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Text4 = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Int1 = table.Column<int>(type: "INTEGER", nullable: true),
                    Int2 = table.Column<int>(type: "INTEGER", nullable: true),
                    Int3 = table.Column<int>(type: "INTEGER", nullable: true),
                    Int4 = table.Column<int>(type: "INTEGER", nullable: true),
                    Decimal1 = table.Column<decimal>(type: "TEXT", nullable: true),
                    Decimal2 = table.Column<decimal>(type: "TEXT", nullable: true),
                    DateTime1 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DateTime2 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SelectionId = table.Column<int>(type: "INTEGER", nullable: false)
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
                name: "IX_SelectionItems_SelectionId",
                table: "SelectionItems",
                column: "SelectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_BinaryData_Headers_HeaderId",
                table: "BinaryData",
                column: "HeaderId",
                principalTable: "Headers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BinaryData_Items_ItemId",
                table: "BinaryData",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BinaryData_SelectionItems_SelectionItemId",
                table: "BinaryData",
                column: "SelectionItemId",
                principalTable: "SelectionItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BinaryData_Headers_HeaderId",
                table: "BinaryData");

            migrationBuilder.DropForeignKey(
                name: "FK_BinaryData_Items_ItemId",
                table: "BinaryData");

            migrationBuilder.DropForeignKey(
                name: "FK_BinaryData_SelectionItems_SelectionItemId",
                table: "BinaryData");

            migrationBuilder.DropTable(
                name: "SelectionItems");

            migrationBuilder.DropTable(
                name: "Selections");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StateMachines",
                table: "StateMachines");

            migrationBuilder.DropIndex(
                name: "IX_BinaryData_HeaderId",
                table: "BinaryData");

            migrationBuilder.DropIndex(
                name: "IX_BinaryData_ItemId",
                table: "BinaryData");

            migrationBuilder.DropIndex(
                name: "IX_BinaryData_SelectionItemId",
                table: "BinaryData");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "StateMachines");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "StateMachines");

            migrationBuilder.DropColumn(
                name: "SelectionItemId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "SelectionItemId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "Headers");

            migrationBuilder.DropColumn(
                name: "FileId",
                table: "BinaryData");

            migrationBuilder.DropColumn(
                name: "ThumbnailData",
                table: "BinaryData");

            migrationBuilder.RenameColumn(
                name: "SelectionItemId",
                table: "BinaryData",
                newName: "IdItem");

            migrationBuilder.RenameColumn(
                name: "ItemId",
                table: "BinaryData",
                newName: "IdHeader");

            migrationBuilder.RenameColumn(
                name: "HeaderId",
                table: "BinaryData",
                newName: "IdFile");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Items",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text6",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text5",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text4",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text3",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text2",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text1",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Int2",
                table: "Items",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Int1",
                table: "Items",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Decimal2",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Decimal1",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Headers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text6",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text5",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text4",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text3",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text2",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text1",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Int1",
                table: "Headers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Decimal1",
                table: "Headers",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "Data",
                table: "BinaryData",
                type: "BLOB",
                nullable: false,
                defaultValue: new byte[0],
                oldClrType: typeof(byte[]),
                oldType: "BLOB",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StateMachines",
                table: "StateMachines",
                column: "Name");

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DateTime1 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DateTime2 = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Decimal1 = table.Column<decimal>(type: "TEXT", nullable: false),
                    Decimal2 = table.Column<decimal>(type: "TEXT", nullable: false),
                    Int1 = table.Column<int>(type: "INTEGER", nullable: false),
                    Int2 = table.Column<int>(type: "INTEGER", nullable: false),
                    Int3 = table.Column<int>(type: "INTEGER", nullable: false),
                    Int4 = table.Column<int>(type: "INTEGER", nullable: false),
                    Text1 = table.Column<string>(type: "TEXT", nullable: false),
                    Text2 = table.Column<string>(type: "TEXT", nullable: false),
                    Text3 = table.Column<string>(type: "TEXT", nullable: false),
                    Text4 = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.Id);
                });
        }
    }
}