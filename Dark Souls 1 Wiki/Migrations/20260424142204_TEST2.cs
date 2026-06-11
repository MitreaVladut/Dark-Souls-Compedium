using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dark_Souls_1_Wiki.Migrations
{
    /// <inheritdoc />
    public partial class TEST2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "asylum.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "taurus.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "gargoyles.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "capra.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "gaping.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/bosses/asylum.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/bosses/taurus.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/bosses/gargoyles.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/bosses/capra.jpg");

            migrationBuilder.UpdateData(
                table: "Bosses",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "/images/bosses/gaping.jpg");
        }
    }
}
