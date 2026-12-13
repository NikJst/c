using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyBlazorServerApp.Migrations
{
    /// <inheritdoc />
    public partial class HighligHighlight2 : Migration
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
                columns: new[] { "UserId", "PostId" });

            migrationBuilder.CreateIndex(
                name: "IX_Highlights_Id",
                table: "Highlights",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Highlights",
                table: "Highlights");

            migrationBuilder.DropIndex(
                name: "IX_Highlights_Id",
                table: "Highlights");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Highlights",
                table: "Highlights",
                column: "Id");
        }
    }
}
