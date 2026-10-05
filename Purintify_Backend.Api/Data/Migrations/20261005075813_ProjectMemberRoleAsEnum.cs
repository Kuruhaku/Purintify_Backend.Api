using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProjectMemberRoleAsEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_labels_ProjectId",
                table: "labels");

            migrationBuilder.CreateIndex(
                name: "IX_labels_ProjectId_Name",
                table: "labels",
                columns: new[] { "ProjectId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_labels_ProjectId_Name",
                table: "labels");

            migrationBuilder.CreateIndex(
                name: "IX_labels_ProjectId",
                table: "labels",
                column: "ProjectId");
        }
    }
}
