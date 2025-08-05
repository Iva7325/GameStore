using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameStore.Data.Migrations;

/// <inheritdoc />
public partial class ExtendOrderEntityFieldsToMatchMongoDbOrderDocument : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "EmployeeId",
            table: "Orders",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<double>(
            name: "Freight",
            table: "Orders",
            type: "float",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "RequiredDate",
            table: "Orders",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShipAddress",
            table: "Orders",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShipCity",
            table: "Orders",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShipCountry",
            table: "Orders",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShipName",
            table: "Orders",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShipPostalCode",
            table: "Orders",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShipRegion",
            table: "Orders",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ShipVia",
            table: "Orders",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ShippedDate",
            table: "Orders",
            type: "datetime2",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EmployeeId",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "Freight",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "RequiredDate",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShipAddress",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShipCity",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShipCountry",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShipName",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShipPostalCode",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShipRegion",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShipVia",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ShippedDate",
            table: "Orders");
    }
}
