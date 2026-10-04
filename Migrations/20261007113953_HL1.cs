using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyBlazorServerApp.Migrations
{
    /// <inheritdoc />
    public partial class HL1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Highlights",
                table: "Highlights");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Highlights",
                table: "Highlights",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Highlights_UserId",
                table: "Highlights",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Highlights",
                table: "Highlights");

            migrationBuilder.DropIndex(
                name: "IX_Highlights_UserId",
                table: "Highlights");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Highlights",
                table: "Highlights",
                columns: new[] { "UserId", "PostId" });
        }
    }
}
