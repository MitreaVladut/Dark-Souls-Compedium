using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dark_Souls_1_Wiki.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Armors",
                columns: new[] { "Id", "Description", "Image", "Location", "Name", "Type", "Weight" },
                values: new object[,]
                {
                    { 1, "Burned armor.", "/images/armor/bk_set.jpg", "Kiln of the First Flame", "Black Knight Set", "Heavy", 30 },
                    { 2, "Rock-solid defense.", "/images/armor/havel.jpg", "Anor Londo", "Havel's Set", "Heavy", 50 },
                    { 3, "High magic defense.", "/images/armor/dingy.jpg", "Firelink Shrine", "Dingy Set", "Light", 5 },
                    { 4, "Sentinel defense.", "/images/armor/giant.jpg", "Anor Londo", "Giant Armor Set", "Heavy", 45 }
                });

            migrationBuilder.InsertData(
                table: "Bosses",
                columns: new[] { "Id", "Description", "ImageUrl", "Location", "LocationId", "Name" },
                values: new object[,]
                {
                    { 1, "Tutorial boss.", "/images/bosses/asylum.jpg", "Undead Asylum", null, "Asylum Demon" },
                    { 2, "Bridge fight.", "/images/bosses/taurus.jpg", "Undead Burg", null, "Taurus Demon" },
                    { 3, "Two at once.", "/images/bosses/gargoyles.jpg", "Undead Parish", null, "Bell Gargoyle" },
                    { 4, "Tight room with dogs.", "/images/bosses/capra.jpg", "Lower Undead Burg", null, "Capra Demon" },
                    { 5, "Huge but slow.", "/images/bosses/gaping.jpg", "The Depths", null, "Gaping Dragon" }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "Id", "ConnectedTo", "Description", "Image", "KeyFeatures", "Name" },
                values: new object[,]
                {
                    { 1, "Undead Burg, Parish", "Main hub.", "/images/locations/firelink.jpg", "Bonfire, NPCs", "Firelink Shrine" },
                    { 2, "Firelink, Depths", "Lower city ruins.", "/images/locations/burg.jpg", "Merchant", "Undead Burg" },
                    { 3, "Great Hollow", "Great Hollow base.", "/images/locations/ashlake.jpg", "Ancient Dragon", "Ash Lake" },
                    { 4, "Firelink, Abyss", "Flooded city.", "/images/locations/newlondo.jpg", "Ghosts", "New Londo Ruins" }
                });

            migrationBuilder.InsertData(
                table: "Weapons",
                columns: new[] { "Id", "Damage", "Description", "ImageUrl", "Name", "Type" },
                values: new object[,]
                {
                    { 1, "130", "Massive sword.", "/images/weapons/zweihander.png", "Zweihander", "Ultra Greatsword" },
                    { 2, "220", "Heavy knight blade.", "/images/weapons/bkgs.png", "Black Knight Greatsword", "Ultra Greatsword" },
                    { 3, "0", "Stamina recovery up.", "/images/weapons/grass_shield.png", "Grass Crest Shield", "Shield" },
                    { 4, "110", "Jagged ghost weapon.", "/images/weapons/ghost_blade.png", "Ghost Blade", "Dagger" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 2);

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
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 2);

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
                keyValue: 1);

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
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 1);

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
        }
    }
}
