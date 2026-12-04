using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSmartAI.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderRequestProtection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "CropOrders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CropOrders_BuyerId_RequestId",
                table: "CropOrders",
                columns: new[] { "BuyerId", "RequestId" },
                unique: true,
                filter: "[RequestId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CropOrders_BuyerId_RequestId",
                table: "CropOrders");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "CropOrders");
        }
    }
}
