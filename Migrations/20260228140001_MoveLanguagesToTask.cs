using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusHub.Migrations
{
    /// <inheritdoc />
    public partial class MoveLanguagesToTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SourceLanguage",
                table: "TranslationProjects");

            migrationBuilder.DropColumn(
                name: "TargetLanguage",
                table: "TranslationProjects");

            migrationBuilder.AddColumn<string>(
                name: "SourceLanguage",
                table: "TranslationTasks",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TargetLanguage",
                table: "TranslationTasks",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SourceLanguage",
                table: "TranslationTasks");

            migrationBuilder.DropColumn(
                name: "TargetLanguage",
                table: "TranslationTasks");

            migrationBuilder.AddColumn<string>(
                name: "SourceLanguage",
                table: "TranslationProjects",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TargetLanguage",
                table: "TranslationProjects",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
