using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusHub.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTranslator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TranslationTasks_Translators_TranslatorId",
                table: "TranslationTasks");

            migrationBuilder.DropTable(
                name: "Translators");

            migrationBuilder.DropIndex(
                name: "IX_TranslationTasks_TranslatorId",
                table: "TranslationTasks");

            migrationBuilder.DropColumn(
                name: "TranslatorId",
                table: "TranslationTasks");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TranslatorId",
                table: "TranslationTasks",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Translators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translators", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TranslationTasks_TranslatorId",
                table: "TranslationTasks",
                column: "TranslatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_TranslationTasks_Translators_TranslatorId",
                table: "TranslationTasks",
                column: "TranslatorId",
                principalTable: "Translators",
                principalColumn: "Id");
        }
    }
}
