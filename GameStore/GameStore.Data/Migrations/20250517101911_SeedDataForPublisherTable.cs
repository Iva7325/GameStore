using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameStore.Data.Migrations;

/// <inheritdoc />
public partial class SeedDataForPublisherTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
#pragma warning disable IDE0300 // Simplify collection initialization
#pragma warning disable CA1861 // Avoid constant arrays as arguments
        migrationBuilder.InsertData(
            table: "Publisher",
            columns: new[] { "Id", "CompanyName", "Description", "HomePage" },
            values: new object[,]
            {
                { new Guid("30000000-0000-0000-0000-000000000001"), "Epic Games", "American video game and software developer and publisher.", "https://www.epicgames.com" },
                { new Guid("30000000-0000-0000-0000-000000000002"), "Valve Corporation", "Developer of games like Half-Life and the Steam platform.", "https://www.valvesoftware.com" },
                { new Guid("30000000-0000-0000-0000-000000000003"), "CD Projekt", "Polish video game developer, publisher, and distributor.", "https://www.cdprojekt.com" },
            });
#pragma warning restore CA1861 // Avoid constant arrays as arguments
#pragma warning restore IDE0300 // Simplify collection initialization
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Publisher",
            keyColumn: "Id",
            keyValue: new Guid("30000000-0000-0000-0000-000000000001"));

        migrationBuilder.DeleteData(
            table: "Publisher",
            keyColumn: "Id",
            keyValue: new Guid("30000000-0000-0000-0000-000000000002"));

        migrationBuilder.DeleteData(
            table: "Publisher",
            keyColumn: "Id",
            keyValue: new Guid("30000000-0000-0000-0000-000000000003"));
    }
}
