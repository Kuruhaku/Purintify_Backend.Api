using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purintify_Backend.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAvatarColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvatarColor",
                table: "users",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarColor",
                table: "users");
        }
    }
}
