using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameStore.Data.Migrations;

/// <inheritdoc />
public partial class RenameGameIdToProductId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrderGames_Games_GameId",
            table: "OrderGames");

        migrationBuilder.RenameColumn(
            name: "GameId",
            table: "OrderGames",
            newName: "ProductId");

        migrationBuilder.RenameIndex(
            name: "IX_OrderGames_OrderId_GameId",
            table: "OrderGames",
            newName: "IX_OrderGames_OrderId_ProductId");

        migrationBuilder.RenameIndex(
            name: "IX_OrderGames_GameId",
            table: "OrderGames",
            newName: "IX_OrderGames_ProductId");

        migrationBuilder.AddForeignKey(
            name: "FK_OrderGames_Games_ProductId",
            table: "OrderGames",
            column: "ProductId",
            principalTable: "Games",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrderGames_Games_ProductId",
            table: "OrderGames");

        migrationBuilder.RenameColumn(
            name: "ProductId",
            table: "OrderGames",
            newName: "GameId");

        migrationBuilder.RenameIndex(
            name: "IX_OrderGames_ProductId",
            table: "OrderGames",
            newName: "IX_OrderGames_GameId");

        migrationBuilder.RenameIndex(
            name: "IX_OrderGames_OrderId_ProductId",
            table: "OrderGames",
            newName: "IX_OrderGames_OrderId_GameId");

        migrationBuilder.AddForeignKey(
            name: "FK_OrderGames_Games_GameId",
            table: "OrderGames",
            column: "GameId",
            principalTable: "Games",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
