using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class GuideVotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BlogLikes_BlogId",
                table: "BlogLikes");

            migrationBuilder.DropColumn(
                name: "TrashCount",
                table: "BlogLikes");

            migrationBuilder.DropColumn(
                name: "UsefulCount",
                table: "BlogLikes");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "BlogLikes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                table: "BlogLikes",
                type: "nvarchar(45)",
                maxLength: 45,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUseful",
                table: "BlogLikes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_BlogLikes_BlogId_IpAddress",
                table: "BlogLikes",
                columns: new[] { "BlogId", "IpAddress" },
                unique: true,
                filter: "[UserId] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BlogLikes_BlogId_UserId",
                table: "BlogLikes",
                columns: new[] { "BlogId", "UserId" },
                unique: true,
                filter: "[UserId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BlogLikes_BlogId_IpAddress",
                table: "BlogLikes");

            migrationBuilder.DropIndex(
                name: "IX_BlogLikes_BlogId_UserId",
                table: "BlogLikes");

            migrationBuilder.DropColumn(
                name: "IpAddress",
                table: "BlogLikes");

            migrationBuilder.DropColumn(
                name: "IsUseful",
                table: "BlogLikes");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "BlogLikes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrashCount",
                table: "BlogLikes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UsefulCount",
                table: "BlogLikes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BlogLikes_BlogId",
                table: "BlogLikes",
                column: "BlogId");
        }
    }
}
