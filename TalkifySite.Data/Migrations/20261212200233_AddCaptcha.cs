using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCaptcha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Captchas",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    SiteKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SecretKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CaptchaType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Captchas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CaptchaSettings",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaptchaType = table.Column<int>(type: "int", nullable: false),
                    CaptchaSection = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaptchaSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CaptchaSettings",
                columns: new[] { "Id", "CaptchaSection", "CaptchaType", "CreatedDate", "DeletedDate", "IsDeleted" },
                values: new object[,]
                {
                    { (short)1, 0, 3, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false },
                    { (short)2, 1, 3, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false },
                    { (short)3, 2, 3, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false },
                    { (short)4, 3, 3, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false },
                    { (short)5, 4, 3, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false }
                });

            migrationBuilder.InsertData(
                table: "Captchas",
                columns: new[] { "Id", "CaptchaType", "CreatedDate", "DeletedDate", "IsActive", "IsDeleted", "SecretKey", "SiteKey", "Title" },
                values: new object[,]
                {
                    { (short)1, 4, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, "", "", "ar captcha" },
                    { (short)2, 0, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, "", "", "google recaptcha 2" },
                    { (short)3, 1, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, "", "", "google recaptcha 3" }
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "DisplayName", "IsDeleted", "ParentId", "UniqueName" },
                values: new object[,]
                {
                    { (short)341, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت کپتچا", false, null, "CaptchaManagement" },
                    { (short)342, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "کلیدهای کپتچا", false, (short)341, "CaptchaList" },
                    { (short)343, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش کلید کپتچا", false, (short)341, "UpdateCaptcha" },
                    { (short)344, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "کپتچای فرم‌ها", false, (short)341, "UpdateCaptchaSetting" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { (short)341, (short)1 },
                    { (short)342, (short)1 },
                    { (short)343, (short)1 },
                    { (short)344, (short)1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Captchas_CaptchaType",
                table: "Captchas",
                column: "CaptchaType",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaptchaSettings_CaptchaSection",
                table: "CaptchaSettings",
                column: "CaptchaSection",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Captchas");

            migrationBuilder.DropTable(
                name: "CaptchaSettings");

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)341, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)342, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)343, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)344, (short)1 });

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)342);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)343);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)344);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)341);
        }
    }
}
