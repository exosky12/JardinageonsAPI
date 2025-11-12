using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Stub.Migrations
{
    /// <inheritdoc />
    public partial class migrationVegetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Seeds",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<float>(type: "REAL", nullable: false),
                    Germinationtime = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    VegetableId = table.Column<int>(type: "INTEGER", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seeds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vegetables",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    GerminationTime = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    SowingStart = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SowingEnd = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HarvestStart = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HarvestEnd = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vegetables", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Seeds",
                columns: new[] { "Id", "Description", "ExpiryDate", "Germinationtime", "Name", "Quantity", "VegetableId" },
                values: new object[,]
                {
                    { 1L, "A juicy red tomato seed.", new DateTime(2027, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "Tomato", 10f, null },
                    { 2L, "A crunchy orange carrot seed.", new DateTime(2027, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, "Carrot", 15f, null }
                });

            migrationBuilder.InsertData(
                table: "Vegetables",
                columns: new[] { "Id", "Description", "GerminationTime", "HarvestEnd", "HarvestStart", "Name", "SowingEnd", "SowingStart" },
                values: new object[,]
                {
                    { 1L, "A juicy red tomato.", 7, new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tomato", new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2L, "A crunchy orange carrot.", 10, new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carrot", new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Seeds");

            migrationBuilder.DropTable(
                name: "Vegetables");
        }
    }
}
