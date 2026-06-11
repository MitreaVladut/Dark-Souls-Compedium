using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dark_Souls_1_Wiki.Migrations
{
    /// <inheritdoc />
    public partial class TEST1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "zweihander.png");

            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "bkgs.png");

            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "grass_shield.png");

            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "ghost_blade.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/weapons/zweihander.png");

            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/weapons/bkgs.png");

            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/weapons/grass_shield.png");

            migrationBuilder.UpdateData(
                table: "Weapons",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/weapons/ghost_blade.png");
        }
    }
}
