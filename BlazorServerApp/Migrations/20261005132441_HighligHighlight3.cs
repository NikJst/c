using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyBlazorServerApp.Migrations
{
    /// <inheritdoc />
    public partial class HighligHighlight3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Highlights_Posts_Id",
                table: "Highlights");

            migrationBuilder.DropForeignKey(
                name: "FK_Highlights_Users_Id",
                table: "Highlights");

            migrationBuilder.DropIndex(
                name: "IX_Highlights_Id",
                table: "Highlights");

            migrationBuilder.CreateIndex(
                name: "IX_Highlights_PostId",
                table: "Highlights",
                column: "PostId");

            migrationBuilder.AddForeignKey(
                name: "FK_Highlights_Posts_PostId",
                table: "Highlights",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Highlights_Users_UserId",
                table: "Highlights",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Highlights_Posts_PostId",
                table: "Highlights");

            migrationBuilder.DropForeignKey(
                name: "FK_Highlights_Users_UserId",
                table: "Highlights");

            migrationBuilder.DropIndex(
                name: "IX_Highlights_PostId",
                table: "Highlights");

            migrationBuilder.CreateIndex(
                name: "IX_Highlights_Id",
                table: "Highlights",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Highlights_Posts_Id",
                table: "Highlights",
                column: "Id",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Highlights_Users_Id",
                table: "Highlights",
                column: "Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
