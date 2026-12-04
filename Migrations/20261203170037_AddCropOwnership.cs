using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSmartAI.Migrations
{
    /// <inheritdoc />
    public partial class AddCropOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FarmerId",
                table: "Crops",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Crops_FarmerId",
                table: "Crops",
                column: "FarmerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Crops_AspNetUsers_FarmerId",
                table: "Crops",
                column: "FarmerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Crops_AspNetUsers_FarmerId",
                table: "Crops");

            migrationBuilder.DropIndex(
                name: "IX_Crops_FarmerId",
                table: "Crops");

            migrationBuilder.DropColumn(
                name: "FarmerId",
                table: "Crops");
        }
    }
}
