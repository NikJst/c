using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyBlazorServerApp.Migrations
{
    /// <inheritdoc />
    public partial class ChatUserIdsToGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """ALTER TABLE "ChatParticipants" ALTER COLUMN "UserId" TYPE uuid USING "UserId"::uuid;""");
            migrationBuilder.Sql(
                """ALTER TABLE "ChatMessages" ALTER COLUMN "SenderId" TYPE uuid USING "SenderId"::uuid;""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """ALTER TABLE "ChatParticipants" ALTER COLUMN "UserId" TYPE text USING "UserId"::text;""");
            migrationBuilder.Sql(
                """ALTER TABLE "ChatMessages" ALTER COLUMN "SenderId" TYPE text USING "SenderId"::text;""");
        }
    }
}
