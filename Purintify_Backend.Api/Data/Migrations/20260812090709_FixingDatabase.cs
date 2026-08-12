using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixingDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_boards_projects_ProjcetId",
                table: "boards");

            migrationBuilder.DropForeignKey(
                name: "FK_issues_projects_Id",
                table: "issues");

            migrationBuilder.RenameColumn(
                name: "ProjcetId",
                table: "boards",
                newName: "ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_boards_ProjcetId",
                table: "boards",
                newName: "IX_boards_ProjectId");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "issues",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.CreateIndex(
                name: "IX_issues_ProjectId",
                table: "issues",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_boards_projects_ProjectId",
                table: "boards",
                column: "ProjectId",
                principalTable: "projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_issues_projects_ProjectId",
                table: "issues",
                column: "ProjectId",
                principalTable: "projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_boards_projects_ProjectId",
                table: "boards");

            migrationBuilder.DropForeignKey(
                name: "FK_issues_projects_ProjectId",
                table: "issues");

            migrationBuilder.DropIndex(
                name: "IX_issues_ProjectId",
                table: "issues");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "boards",
                newName: "ProjcetId");

            migrationBuilder.RenameIndex(
                name: "IX_boards_ProjectId",
                table: "boards",
                newName: "IX_boards_ProjcetId");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "issues",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddForeignKey(
                name: "FK_boards_projects_ProjcetId",
                table: "boards",
                column: "ProjcetId",
                principalTable: "projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_issues_projects_Id",
                table: "issues",
                column: "Id",
                principalTable: "projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
