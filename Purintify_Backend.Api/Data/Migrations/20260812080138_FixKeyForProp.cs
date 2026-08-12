using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixKeyForProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Key",
                table: "projects",
                newName: "ProjectKey");

            migrationBuilder.RenameIndex(
                name: "IX_projects_Key",
                table: "projects",
                newName: "IX_projects_ProjectKey");

            migrationBuilder.RenameColumn(
                name: "Key",
                table: "issues",
                newName: "IssueKey");

            migrationBuilder.RenameIndex(
                name: "IX_issues_Key",
                table: "issues",
                newName: "IX_issues_IssueKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProjectKey",
                table: "projects",
                newName: "Key");

            migrationBuilder.RenameIndex(
                name: "IX_projects_ProjectKey",
                table: "projects",
                newName: "IX_projects_Key");

            migrationBuilder.RenameColumn(
                name: "IssueKey",
                table: "issues",
                newName: "Key");

            migrationBuilder.RenameIndex(
                name: "IX_issues_IssueKey",
                table: "issues",
                newName: "IX_issues_Key");
        }
    }
}
