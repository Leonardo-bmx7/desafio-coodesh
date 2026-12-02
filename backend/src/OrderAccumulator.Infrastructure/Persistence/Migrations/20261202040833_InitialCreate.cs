using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderAccumulator.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261202040833_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ExposicoesFinanceiras",
            columns: table => new
            {
                Ativo = table.Column<int>(type: "int", nullable: false),
                Valor = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ExposicoesFinanceiras", x => x.Ativo);
            });

        migrationBuilder.CreateTable(
            name: "Ordens",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Ativo = table.Column<int>(type: "int", nullable: false),
                Lado = table.Column<int>(type: "int", nullable: false),
                Quantidade = table.Column<int>(type: "int", nullable: false),
                Preco = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                DataHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                MotivoRejeicao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ordens", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "ExposicoesFinanceiras",
            columns: new[] { "Ativo", "Valor" },
            values: new object[,]
            {
                { 1, 0m },
                { 2, 0m },
                { 3, 0m }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ExposicoesFinanceiras");

        migrationBuilder.DropTable(
            name: "Ordens");
    }
}
