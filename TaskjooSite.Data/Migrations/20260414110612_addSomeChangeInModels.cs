using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskjooSite.Data.Migrations
{
    /// <inheritdoc />
    public partial class addSomeChangeInModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsUserGuide",
                table: "Blogs");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ContactForms",
                newName: "FullName");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "ContactForms",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "BlogType",
                table: "Blogs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subject",
                table: "ContactForms");

            migrationBuilder.DropColumn(
                name: "BlogType",
                table: "Blogs");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "ContactForms",
                newName: "Name");

            migrationBuilder.AddColumn<bool>(
                name: "IsUserGuide",
                table: "Blogs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
