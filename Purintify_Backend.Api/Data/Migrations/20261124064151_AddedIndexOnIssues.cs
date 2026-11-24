using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedIndexOnIssues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_sprints_BoardId",
                table: "sprints");

            migrationBuilder.DropIndex(
                name: "IX_issues_ProjectId",
                table: "issues");

            migrationBuilder.CreateIndex(
                name: "IX_sprints_BoardId_State",
                table: "sprints",
                columns: new[] { "BoardId", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_issues_ProjectId_IssueKey",
                table: "issues",
                columns: new[] { "ProjectId", "IssueKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_issues_ProjectId_IssueType_SprintId",
                table: "issues",
                columns: new[] { "ProjectId", "IssueType", "SprintId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_sprints_BoardId_State",
                table: "sprints");

            migrationBuilder.DropIndex(
                name: "IX_issues_ProjectId_IssueKey",
                table: "issues");

            migrationBuilder.DropIndex(
                name: "IX_issues_ProjectId_IssueType_SprintId",
                table: "issues");

            migrationBuilder.CreateIndex(
                name: "IX_sprints_BoardId",
                table: "sprints",
                column: "BoardId");

            migrationBuilder.CreateIndex(
                name: "IX_issues_ProjectId",
                table: "issues",
                column: "ProjectId");
        }
    }
}
