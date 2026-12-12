using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSeo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SeoNotFoundLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Path = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Referrer = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    HitCount = table.Column<int>(type: "int", nullable: false),
                    LastHitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeoNotFoundLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SeoPages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Path = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    CustomSlug = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Keywords = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CanonicalUrl = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    RobotsIndex = table.Column<bool>(type: "bit", nullable: true),
                    RobotsFollow = table.Column<bool>(type: "bit", nullable: true),
                    OgTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OgDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OgType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Image = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    ImageAlt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TwitterCard = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StructuredData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludeInSitemap = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeoPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SeoRedirects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromPath = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ToUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    HitCount = table.Column<int>(type: "int", nullable: false),
                    LastHitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeoRedirects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SeoSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteUrl = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    SiteName = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    DefaultTitle = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    TitleTemplate = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    DefaultDescription = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    DefaultKeywords = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    DefaultRobotsIndex = table.Column<bool>(type: "bit", nullable: false),
                    DefaultRobotsFollow = table.Column<bool>(type: "bit", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    Locale = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    OgTitle = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    OgDescription = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    OgType = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    DefaultImage = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    TwitterCard = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    TwitterSite = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    EnableOrganizationSchema = table.Column<bool>(type: "bit", nullable: false),
                    EnableBreadcrumbSchema = table.Column<bool>(type: "bit", nullable: false),
                    EnableContentSchema = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationName = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    OrganizationLogo = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    EnableLocalBusinessSchema = table.Column<bool>(type: "bit", nullable: false),
                    LocalBusinessType = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    AddressLocality = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    AddressRegion = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    AddressCountry = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    GeoLatitude = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    GeoLongitude = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    OpeningHours = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomStructuredData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoogleVerification = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    BingVerification = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    YandexVerification = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    OtherVerifications = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogTitleTemplate = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    BlogDescriptionTemplate = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    GuideTitleTemplate = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    GuideDescriptionTemplate = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    NoIndexFilteredPages = table.Column<bool>(type: "bit", nullable: false),
                    NoIndexPaginatedPages = table.Column<bool>(type: "bit", nullable: false),
                    SitemapEnabled = table.Column<bool>(type: "bit", nullable: false),
                    SitemapIncludePages = table.Column<bool>(type: "bit", nullable: false),
                    SitemapIncludeBlogs = table.Column<bool>(type: "bit", nullable: false),
                    SitemapIncludeGuides = table.Column<bool>(type: "bit", nullable: false),
                    SitemapIncludeImages = table.Column<bool>(type: "bit", nullable: false),
                    SitemapExcludedPaths = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RobotsTxt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeoSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "DisplayName", "IsDeleted", "ParentId", "UniqueName" },
                values: new object[] { (short)351, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت سئو", false, null, "SeoManagement" });

            migrationBuilder.InsertData(
                table: "SeoPages",
                columns: new[] { "Id", "CanonicalUrl", "CreatedDate", "CustomSlug", "DeletedDate", "Description", "Image", "ImageAlt", "IncludeInSitemap", "IsDeleted", "IsSystem", "Keywords", "Name", "OgDescription", "OgTitle", "OgType", "Path", "RobotsFollow", "RobotsIndex", "StructuredData", "Title", "TwitterCard" },
                values: new object[,]
                {
                    { 1, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "تاکیفای؛ جلسه آنلاین، وبینار و گفتگوی تیمی به فارسی، با ضبط جلسه، اتاق انتظار و کنترل دسترسی.", null, null, true, false, true, null, "صفحه اصلی", null, null, null, "/", null, null, null, "تاکیفای | جلسه آنلاین و همکاری تیمی", null },
                    { 2, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "همه امکانات تاکیفای: جلسه تصویری، اشتراک صفحه، ضبط، اتاق انتظار، وبینار و گفتگوی تیمی.", null, null, true, false, true, null, "امکانات", null, null, null, "/features", null, null, null, "امکانات تاکیفای", null },
                    { 3, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "تاکیفای برای تیم‌ها، کلاس‌های آنلاین، مشاوره و برگزاری وبینار چه می‌کند.", null, null, true, false, true, null, "کاربردها", null, null, null, "/use-cases", null, null, null, "کاربردهای تاکیفای", null },
                    { 4, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "طرح‌های تاکیفای را از نظر ظرفیت جلسه، مدت و فضای ضبط مقایسه کنید و متناسب با تیم خود انتخاب کنید.", null, null, true, false, true, null, "تعرفه‌ها", null, null, null, "/pricing", null, null, null, "تعرفه‌ها و طرح‌ها", null },
                    { 5, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "با تاکیفای و هدف آن از ساخت ابزار ارتباط آنلاین آشنا شوید.", null, null, true, false, true, null, "درباره ما", null, null, null, "/about", null, null, null, "درباره ما", null },
                    { 6, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "برای پرسش، پیشنهاد یا گزارش مشکل با تیم تاکیفای در ارتباط باشید.", null, null, true, false, true, null, "تماس با ما", null, null, null, "/contact", null, null, null, "تماس با ما", null },
                    { 7, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "پاسخ پرسش‌های رایج درباره برگزاری جلسه، حساب کاربری، طرح‌ها و پرداخت در تاکیفای.", null, null, true, false, true, null, "پرسش‌های پرتکرار", null, null, null, "/faq", null, null, null, "پرسش‌های پرتکرار", null },
                    { 8, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "نوشته‌هایی درباره جلسه آنلاین، کار تیمی از راه دور و استفاده بهتر از تاکیفای.", null, null, true, false, true, null, "وبلاگ", null, null, null, "/blog", null, null, null, "وبلاگ تاکیفای", null },
                    { 9, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "راهنماهای کوتاه و کاربردی برای کار با تاکیفای، همراه با ویدیو.", null, null, true, false, true, null, "مرکز راهنما", null, null, null, "/help-desk", null, null, null, "مرکز راهنما", null },
                    { 10, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "شرایط استفاده از خدمات تاکیفای.", null, null, true, false, true, null, "قوانین استفاده", null, null, null, "/rules", null, null, null, "قوانین استفاده", null },
                    { 11, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "تاکیفای با اطلاعات کاربران چه می‌کند.", null, null, true, false, true, null, "حریم خصوصی", null, null, null, "/privacy", null, null, null, "حریم خصوصی", null }
                });

            migrationBuilder.InsertData(
                table: "SeoSettings",
                columns: new[] { "Id", "AddressCountry", "AddressLocality", "AddressRegion", "BingVerification", "BlogDescriptionTemplate", "BlogTitleTemplate", "CreatedDate", "CustomStructuredData", "DefaultDescription", "DefaultImage", "DefaultKeywords", "DefaultRobotsFollow", "DefaultRobotsIndex", "DefaultTitle", "DeletedDate", "EnableBreadcrumbSchema", "EnableContentSchema", "EnableLocalBusinessSchema", "EnableOrganizationSchema", "GeoLatitude", "GeoLongitude", "GoogleVerification", "GuideDescriptionTemplate", "GuideTitleTemplate", "IsDeleted", "Language", "LocalBusinessType", "Locale", "NoIndexFilteredPages", "NoIndexPaginatedPages", "OgDescription", "OgTitle", "OgType", "OpeningHours", "OrganizationLogo", "OrganizationName", "OtherVerifications", "PostalCode", "RobotsTxt", "SiteName", "SiteUrl", "SitemapEnabled", "SitemapExcludedPaths", "SitemapIncludeBlogs", "SitemapIncludeGuides", "SitemapIncludeImages", "SitemapIncludePages", "TitleTemplate", "TwitterCard", "TwitterSite", "YandexVerification" },
                values: new object[] { 1, "IR", null, null, null, "{summary}", "{title}", new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تاکیفای؛ جلسه آنلاین، وبینار و گفتگوی تیمی به فارسی، با ضبط جلسه، اتاق انتظار و کنترل دسترسی.", null, null, true, true, "تاکیفای | جلسه آنلاین و همکاری تیمی", null, true, true, false, true, null, null, null, "{summary}", "{title}", false, "fa", "ProfessionalService", "fa_IR", true, false, null, null, "website", null, null, "Talkify", null, null, "User-agent: *\nAllow: /\nDisallow: /admin\nDisallow: /Admin\nDisallow: /userpanel\nDisallow: /Userpanel\nDisallow: /payment/\nDisallow: /start-pay/\nDisallow: /support-chat/\nDisallow: /captcha/\nDisallow: /m/\nDisallow: /r/", "تاکیفای", "https://localhost", true, null, true, true, true, true, "{title} | {site}", "summary_large_image", null, null });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[] { (short)351, (short)1 });

            migrationBuilder.CreateIndex(
                name: "IX_SeoNotFoundLogs_Path",
                table: "SeoNotFoundLogs",
                column: "Path",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeoPages_CustomSlug",
                table: "SeoPages",
                column: "CustomSlug",
                unique: true,
                filter: "[CustomSlug] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SeoPages_Path",
                table: "SeoPages",
                column: "Path",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeoRedirects_FromPath",
                table: "SeoRedirects",
                column: "FromPath",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SeoNotFoundLogs");

            migrationBuilder.DropTable(
                name: "SeoPages");

            migrationBuilder.DropTable(
                name: "SeoRedirects");

            migrationBuilder.DropTable(
                name: "SeoSettings");

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)351, (short)1 });

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)351);
        }
    }
}
