using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class SiteAlertsAndReportagePlacement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReportageLocation",
                table: "Reportage");

            migrationBuilder.RenameColumn(
                name: "ReportageSection",
                table: "Reportage",
                newName: "Placement");

            migrationBuilder.CreateTable(
                name: "SiteAlert",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Destination = table.Column<short>(type: "smallint", nullable: true),
                    ShowInAllSitePages = table.Column<bool>(type: "bit", nullable: false),
                    ShowInAllUserpanelPages = table.Column<bool>(type: "bit", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteAlert", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SiteAlert_Destination",
                table: "SiteAlert",
                column: "Destination");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteAlert");

            migrationBuilder.RenameColumn(
                name: "Placement",
                table: "Reportage",
                newName: "ReportageSection");

            migrationBuilder.AddColumn<byte>(
                name: "ReportageLocation",
                table: "Reportage",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }
    }
}
