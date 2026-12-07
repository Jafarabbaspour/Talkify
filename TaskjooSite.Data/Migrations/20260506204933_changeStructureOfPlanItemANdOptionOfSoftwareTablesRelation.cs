using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskjooSite.Data.Migrations
{
    /// <inheritdoc />
    public partial class changeStructureOfPlanItemANdOptionOfSoftwareTablesRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OptionsOfSoftware_PlanItems_PlanItemId",
                table: "OptionsOfSoftware");

            migrationBuilder.DropIndex(
                name: "IX_OptionsOfSoftware_PlanItemId",
                table: "OptionsOfSoftware");

            migrationBuilder.AlterColumn<string>(
                name: "ShortDescription",
                table: "OptionsOfSoftware",
                type: "nvarchar(max)",
                maxLength: 10000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "OptionsOfSoftware",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AdditionalInfo",
                table: "OptionsOfSoftware",
                type: "nvarchar(max)",
                maxLength: 10000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "PlanItemOptionOfSoftware",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanItemId = table.Column<int>(type: "int", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanItemOptionOfSoftware", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanItemOptionOfSoftware_OptionsOfSoftware_OptionId",
                        column: x => x.OptionId,
                        principalTable: "OptionsOfSoftware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanItemOptionOfSoftware_PlanItems_PlanItemId",
                        column: x => x.PlanItemId,
                        principalTable: "PlanItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlanItemOptionOfSoftware_OptionId",
                table: "PlanItemOptionOfSoftware",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanItemOptionOfSoftware_PlanItemId",
                table: "PlanItemOptionOfSoftware",
                column: "PlanItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlanItemOptionOfSoftware");

            migrationBuilder.AlterColumn<string>(
                name: "ShortDescription",
                table: "OptionsOfSoftware",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 10000);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "OptionsOfSoftware",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "AdditionalInfo",
                table: "OptionsOfSoftware",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 10000);

            migrationBuilder.CreateIndex(
                name: "IX_OptionsOfSoftware_PlanItemId",
                table: "OptionsOfSoftware",
                column: "PlanItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_OptionsOfSoftware_PlanItems_PlanItemId",
                table: "OptionsOfSoftware",
                column: "PlanItemId",
                principalTable: "PlanItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
