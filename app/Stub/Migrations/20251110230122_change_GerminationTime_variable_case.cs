using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stub.Migrations
{
    /// <inheritdoc />
    public partial class change_GerminationTime_variable_case : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Germinationtime",
                table: "Seeds",
                newName: "GerminationTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GerminationTime",
                table: "Seeds",
                newName: "Germinationtime");
        }
    }
}
