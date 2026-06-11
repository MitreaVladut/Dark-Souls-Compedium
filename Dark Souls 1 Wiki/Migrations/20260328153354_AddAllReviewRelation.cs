using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dark_Souls_1_Wiki.Migrations
{
    /// <inheritdoc />
    public partial class AddAllReviewRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArmorId",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ArmorId",
                table: "Reviews",
                column: "ArmorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Armors_ArmorId",
                table: "Reviews",
                column: "ArmorId",
                principalTable: "Armors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Armors_ArmorId",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_ArmorId",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "ArmorId",
                table: "Reviews");
        }
    }
}
