using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedIndexForProjectMemberAndUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_users_DisplayName",
                table: "users",
                column: "DisplayName");

            migrationBuilder.CreateIndex(
                name: "IX_project_members_ProjectId_Role",
                table: "project_members",
                columns: new[] { "ProjectId", "Role" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_DisplayName",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_project_members_ProjectId_Role",
                table: "project_members");
        }
    }
}
