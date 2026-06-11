using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dark_Souls_1_Wiki.Migrations
{
    /// <inheritdoc />
    public partial class RANDOM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ArmorId", "AuthorNickname", "BossId", "Content", "CreatedAt", "LocationId", "Rating", "WeaponId" },
                values: new object[,]
                {
                    { 1, null, "OscarOfAstora", 1, "A great tutorial. It teaches you the basics", new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, null },
                    { 2, null, "GiantDad", null, "THE LEGEND NEVER DIES. Best weapon for strength builds", new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 1 },
                    { 3, 2, "PoiseMaster", null, "This armor makes you a literal tank, it's heavy and gives you huge poise", new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, null },
                    { 4, null, "CrestfallenWarrior", null, "The music of this zone is so calming", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, null },
                    { 5, null, "BridgeJumper", 2, "Quite the hard battle for the early game, but you can use the staircase at the start for huge fall attack damage.", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
