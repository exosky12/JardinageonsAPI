using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class first2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "VegetableId1",
                table: "Seeds",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Seeds_VegetableId1",
                table: "Seeds",
                column: "VegetableId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Seeds_Vegetables_VegetableId1",
                table: "Seeds",
                column: "VegetableId1",
                principalTable: "Vegetables",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Seeds_Vegetables_VegetableId1",
                table: "Seeds");

            migrationBuilder.DropIndex(
                name: "IX_Seeds_VegetableId1",
                table: "Seeds");

            migrationBuilder.DropColumn(
                name: "VegetableId1",
                table: "Seeds");
        }
    }
}
