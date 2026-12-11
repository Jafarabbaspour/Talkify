using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class addChangesOnTablesProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NotUsefulCount",
                table: "BlogLikes",
                newName: "UserId");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Blogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrashCount",
                table: "BlogLikes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BlogLikes_UserId",
                table: "BlogLikes",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_BlogLikes_Users_UserId",
                table: "BlogLikes",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BlogLikes_Users_UserId",
                table: "BlogLikes");

            migrationBuilder.DropIndex(
                name: "IX_BlogLikes_UserId",
                table: "BlogLikes");

            migrationBuilder.DropColumn(
                name: "Author",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "TrashCount",
                table: "BlogLikes");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "BlogLikes",
                newName: "NotUsefulCount");
        }
    }
}
