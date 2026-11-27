using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BacklogChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_issues_BoardId",
                table: "issues");

            migrationBuilder.CreateIndex(
                name: "IX_sprints_BoardId",
                table: "sprints",
                column: "BoardId",
                unique: true,
                filter: "\"State\" = 'active'");

            migrationBuilder.CreateIndex(
                name: "IX_sprints_BoardId_Name",
                table: "sprints",
                columns: new[] { "BoardId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_issues_BoardId_SprintId",
                table: "issues",
                columns: new[] { "BoardId", "SprintId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_sprints_BoardId",
                table: "sprints");

            migrationBuilder.DropIndex(
                name: "IX_sprints_BoardId_Name",
                table: "sprints");

            migrationBuilder.DropIndex(
                name: "IX_issues_BoardId_SprintId",
                table: "issues");

            migrationBuilder.CreateIndex(
                name: "IX_issues_BoardId",
                table: "issues",
                column: "BoardId");
        }
    }
}
