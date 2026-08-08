using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SocialLinks.Migrations
{
    /// <inheritdoc />
    public partial class SeedPlatforms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Platforms",
                columns: new[] { "Id", "Domain", "IconPath", "Name" },
                values: new object[,]
                {
                    { 1, "facebook.com", "/images/platforms/facebook.ico", "Facebook" },
                    { 2, "github.com", "/images/platforms/github.ico", "GitHub" },
                    { 3, "instagram.com", "/images/platforms/instagram.ico", "Instagram" },
                    { 4, "linkedin.com", "/images/platforms/linkedin.ico", "LinkedIn" },
                    { 5, "reddit.com", "/images/platforms/reddit.ico", "Reddit" },
                    { 6, "snapchat.com", "/images/platforms/snapchat.ico", "Snapchat" },
                    { 7, "spotify.com", "/images/platforms/spotify.ico", "Spotify" },
                    { 8, "tiktok.com", "/images/platforms/tiktok.ico", "TikTok" },
                    { 9, "whatsapp.com", "/images/platforms/whatsapp.ico", "WhatsApp" },
                    { 10, "x.com", "/images/platforms/x.ico", "X" },
                    { 11, "youtube.com", "/images/platforms/youtube.ico", "YouTube" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Platforms",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
