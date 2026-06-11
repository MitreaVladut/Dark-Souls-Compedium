using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dark_Souls_1_Wiki.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAppDbContext_Seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 4);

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

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Armors",
                columns: new[] { "Id", "Description", "ImageUrl", "Location", "Name", "Type", "Weight" },
                values: new object[,]
                {
                    { 1, "Burned armor.", "bk_set.jpg", "Kiln of the First Flame", "Black Knight Set", "Heavy", 30 },
                    { 2, "Rock-solid defense.", "havel.jpg", "Anor Londo", "Havel's Set", "Heavy", 50 },
                    { 3, "High magic defense.", "dingy.jpg", "Firelink Shrine", "Dingy Set", "Light", 5 },
                    { 4, "Sentinel defense.", "giant.jpg", "Anor Londo", "Giant Armor Set", "Heavy", 45 }
                });

            migrationBuilder.InsertData(
                table: "Bosses",
                columns: new[] { "Id", "Description", "ImageUrl", "Location", "LocationId", "Name" },
                values: new object[,]
                {
                    { 1, "Tutorial boss.", "asylum.jpg", "Undead Asylum", null, "Asylum Demon" },
                    { 2, "Bridge fight.", "taurus.jpg", "Undead Burg", null, "Taurus Demon" },
                    { 3, "Two at once.", "gargoyles.jpg", "Undead Parish", null, "Bell Gargoyle" },
                    { 4, "Tight room with dogs.", "capra.jpg", "Lower Undead Burg", null, "Capra Demon" },
                    { 5, "Huge but slow.", "gaping.jpg", "The Depths", null, "Gaping Dragon" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Ultra Greatswords" },
                    { 2, "Shields" },
                    { 3, "Daggers" }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "ConnectedTo", "Description", "ImageUrl", "KeyFeatures", "Name" },
                values: new object[,]
                {
                    { 1, "Undead Burg, Parish", "Main hub.", "firelink.jpg", "Bonfire, NPCs", "Firelink Shrine" },
                    { 2, "Firelink, Depths", "Lower city ruins.", "burg.jpg", "Merchant", "Undead Burg" },
                    { 3, "Great Hollow", "Great Hollow base.", "ashlake.jpg", "Ancient Dragon", "Ash Lake" },
                    { 4, "Firelink, Abyss", "Flooded city.", "newlondo.jpg", "Ghosts", "New Londo Ruins" }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ArmorId", "AuthorNickname", "BossId", "Content", "CreatedAt", "LocationId", "Rating", "WeaponId" },
                values: new object[,]
                {
                    { 1, null, "OscarOfAstora", 1, "A great tutorial. It teaches you the basics", new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, null },
                    { 3, 2, "PoiseMaster", null, "This armor makes you a literal tank, it's heavy and gives you huge poise", new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, null },
                    { 4, null, "CrestfallenWarrior", null, "The music of this zone is so calming", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, null },
                    { 5, null, "BridgeJumper", 2, "Quite the hard battle for the early game, but you can use the staircase at the start for huge fall attack damage.", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, null }
                });

            migrationBuilder.InsertData(
                table: "Weapons",
                columns: new[] { "Id", "CategoryId", "Damage", "Description", "ImageUrl", "Name", "Type" },
                values: new object[,]
                {
                    { 1, 1, "130", "Massive sword.", "zweihander.png", "Zweihander", "Ultra Greatsword" },
                    { 2, 1, "220", "Heavy knight blade.", "bkgs.png", "Black Knight Greatsword", "Ultra Greatsword" },
                    { 3, 2, "0", "Stamina recovery up.", "grass_shield.png", "Grass Crest Shield", "Shield" },
                    { 4, 3, "110", "Jagged ghost weapon.", "ghost_blade.png", "Ghost Blade", "Dagger" }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ArmorId", "AuthorNickname", "BossId", "Content", "CreatedAt", "LocationId", "Rating", "WeaponId" },
                values: new object[] { 2, null, "GiantDad", null, "THE LEGEND NEVER DIES. Best weapon for strength builds", new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, 1 });
        }
    }
}
