using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskjooSite.Data.Migrations
{
    /// <inheritdoc />
    public partial class addShowInMainPageInCustomerReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowInMainPage",
                table: "CustomerReviews",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowInMainPage",
                table: "CustomerReviews");
        }
    }
}
