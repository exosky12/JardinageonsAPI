using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Stub.Migrations
{
    /// <inheritdoc />
    public partial class AddAdvice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Advices",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Month = table.Column<string>(type: "TEXT", nullable: false),
                    Titre = table.Column<string>(type: "TEXT", nullable: false),
                    Advice = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gardens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Canvas_JSON = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gardens", x => x.Id);
                });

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

            migrationBuilder.InsertData(
                table: "Advices",
                columns: new[] { "Id", "Advice", "Month", "Titre" },
                values: new object[,]
                {
                    { 1L, "En Janvier, plantez des oignons pour une récolte abondante au printemps.", "Janvier", "Oignon" },
                    { 2L, "En Février, semez des graines de laitue à l'intérieur pour les transplanter plus tard dans le jardin.", "Février", "Laitue" }
                });

            migrationBuilder.InsertData(
                table: "Gardens",
                columns: new[] { "Id", "Canvas_JSON", "Name" },
                values: new object[,]
                {
                    { 1L, "jardinVide1", "Jardin1" },
                    { 2L, "jardinVide2", "Jardin2" }
                });

            migrationBuilder.InsertData(
                table: "Seeds",
                columns: new[] { "Id", "Description", "ExpiryDate", "Germinationtime", "Name", "Quantity", "VegetableId" },
                values: new object[,]
                {
                    { 1L, "A juicy red tomato seed.", new DateTime(2027, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "Tomato", 10f, null },
                    { 2L, "A crunchy orange carrot seed.", new DateTime(2027, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, "Carrot", 15f, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Advices");

            migrationBuilder.DropTable(
                name: "Gardens");

            migrationBuilder.DropTable(
                name: "Seeds");
        }
    }
}
