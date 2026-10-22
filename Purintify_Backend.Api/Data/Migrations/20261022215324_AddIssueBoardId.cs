using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIssueBoardId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BoardId",
                table: "issues",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_issues_BoardId",
                table: "issues",
                column: "BoardId");

            migrationBuilder.AddForeignKey(
                name: "FK_issues_boards_BoardId",
                table: "issues",
                column: "BoardId",
                principalTable: "boards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_issues_boards_BoardId",
                table: "issues");

            migrationBuilder.DropIndex(
                name: "IX_issues_BoardId",
                table: "issues");

            migrationBuilder.DropColumn(
                name: "BoardId",
                table: "issues");
        }
    }
}
