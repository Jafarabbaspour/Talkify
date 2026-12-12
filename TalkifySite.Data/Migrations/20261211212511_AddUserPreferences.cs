using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    NotifyInviteEmail = table.Column<bool>(type: "bit", nullable: false),
                    NotifyMeetingReminder = table.Column<bool>(type: "bit", nullable: false),
                    NotifyNewMessage = table.Column<bool>(type: "bit", nullable: false),
                    NotifyProductNews = table.Column<bool>(type: "bit", nullable: false),
                    JoinWithMicOn = table.Column<bool>(type: "bit", nullable: false),
                    JoinWithCameraOn = table.Column<bool>(type: "bit", nullable: false),
                    ScreenShare = table.Column<byte>(type: "tinyint", nullable: false),
                    Recording = table.Column<byte>(type: "tinyint", nullable: false),
                    WaitingRoom = table.Column<bool>(type: "bit", nullable: false),
                    AllowChat = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPreferences_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserPreferences_UserId",
                table: "UserPreferences",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserPreferences");
        }
    }
}
