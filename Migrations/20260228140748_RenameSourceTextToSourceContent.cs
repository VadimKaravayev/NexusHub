using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusHub.Migrations
{
    /// <inheritdoc />
    public partial class RenameSourceTextToSourceContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SourceText",
                table: "TranslationTasks",
                newName: "SourceContent");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SourceContent",
                table: "TranslationTasks",
                newName: "SourceText");
        }
    }
}
