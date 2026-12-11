using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class addShowBlogInSoftwareFeaturesSectionInMainPageToBlog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowBlogInSoftwareFeaturesSectionInMainPage",
                table: "Blogs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowBlogInSoftwareFeaturesSectionInMainPage",
                table: "Blogs");
        }
    }
}
