using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CommentReplyFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentId",
                table: "comments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_comments_ParentId",
                table: "comments",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_comments_comments_ParentId",
                table: "comments",
                column: "ParentId",
                principalTable: "comments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comments_comments_ParentId",
                table: "comments");

            migrationBuilder.DropIndex(
                name: "IX_comments_ParentId",
                table: "comments");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "comments");
        }
    }
}
