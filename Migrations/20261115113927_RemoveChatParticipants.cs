using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyBlazorServerApp.Migrations
{
    /// <inheritdoc />
    public partial class RemoveChatParticipants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatParticipants");

            migrationBuilder.Sql("""DELETE FROM "ChatMessages";""");
            migrationBuilder.Sql("""DELETE FROM "ChatRooms";""");

            migrationBuilder.DropColumn(
                name: "IsGroup",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ChatRooms");

            migrationBuilder.AddColumn<Guid>(
                name: "OneUserId",
                table: "ChatRooms",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TwoUserId",
                table: "ChatRooms",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ChatRooms_OneUserId",
                table: "ChatRooms",
                column: "OneUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRooms_TwoUserId",
                table: "ChatRooms",
                column: "TwoUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChatRooms_Users_OneUserId",
                table: "ChatRooms",
                column: "OneUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChatRooms_Users_TwoUserId",
                table: "ChatRooms",
                column: "TwoUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChatRooms_Users_OneUserId",
                table: "ChatRooms");

            migrationBuilder.DropForeignKey(
                name: "FK_ChatRooms_Users_TwoUserId",
                table: "ChatRooms");

            migrationBuilder.DropIndex(
                name: "IX_ChatRooms_OneUserId",
                table: "ChatRooms");

            migrationBuilder.DropIndex(
                name: "IX_ChatRooms_TwoUserId",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "OneUserId",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "TwoUserId",
                table: "ChatRooms");

            migrationBuilder.AddColumn<bool>(
                name: "IsGroup",
                table: "ChatRooms",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ChatRooms",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChatParticipants",
                columns: table => new
                {
                    RoomId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastReadMessageId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatParticipants", x => new { x.RoomId, x.UserId });
                    table.ForeignKey(
                        name: "FK_ChatParticipants_ChatRooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "ChatRooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatParticipants_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChatParticipants_UserId",
                table: "ChatParticipants",
                column: "UserId");
        }
    }
}
