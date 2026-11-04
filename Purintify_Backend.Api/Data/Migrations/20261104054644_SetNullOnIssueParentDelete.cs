using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class SetNullOnIssueParentDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_issues_issues_ParentId",
                table: "issues");

            migrationBuilder.AddForeignKey(
                name: "FK_issues_issues_ParentId",
                table: "issues",
                column: "ParentId",
                principalTable: "issues",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_issues_issues_ParentId",
                table: "issues");

            migrationBuilder.AddForeignKey(
                name: "FK_issues_issues_ParentId",
                table: "issues",
                column: "ParentId",
                principalTable: "issues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
