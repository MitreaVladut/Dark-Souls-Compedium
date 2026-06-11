using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dark_Souls_1_Wiki.Migrations
{
    /// <inheritdoc />
    public partial class TEST3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "bk_set.jpg");

            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "havel.jpg");

            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "dingy.jpg");

            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "giant.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "firelink.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "burg.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "ashlake.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "newlondo.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/armor/bk_set.jpg");

            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/armor/havel.jpg");

            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/armor/dingy.jpg");

            migrationBuilder.UpdateData(
                table: "Armors",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/armor/giant.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/locations/firelink.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/locations/burg.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/locations/ashlake.jpg");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/locations/newlondo.jpg");
        }
    }
}
