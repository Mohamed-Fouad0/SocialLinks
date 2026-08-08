using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SocialLinks.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToUserPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserPlatforms_UserId",
                table: "UserPlatforms");

            migrationBuilder.CreateIndex(
                name: "IX_UserPlatforms_UserId_PlatformId",
                table: "UserPlatforms",
                columns: new[] { "UserId", "PlatformId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserPlatforms_UserId_PlatformId",
                table: "UserPlatforms");

            migrationBuilder.CreateIndex(
                name: "IX_UserPlatforms_UserId",
                table: "UserPlatforms",
                column: "UserId");
        }
    }
}
