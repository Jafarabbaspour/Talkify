using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class PermissionSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "DisplayName", "IsDeleted", "ParentId", "UniqueName" },
                values: new object[,]
                {
                    { (short)1, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ورود به پنل مدیریت", false, null, "Admin" },
                    { (short)11, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت کاربران", false, null, "UserManagement" },
                    { (short)21, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت نقش و دسترسی", false, null, "RoleManagement" },
                    { (short)31, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت تیکت", false, null, "TicketManagement" },
                    { (short)41, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت اولویت تیکت", false, null, "TicketPriorityManagement" },
                    { (short)51, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت بلاگ", false, null, "BlogManagement" },
                    { (short)61, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت دسته‌بندی بلاگ", false, null, "BlogCategoryManagement" },
                    { (short)71, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت سوالات متداول", false, null, "FaqManagement" },
                    { (short)81, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت تماس با ما", false, null, "ContactUsManagement" },
                    { (short)91, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت شغل", false, null, "JobManagement" },
                    { (short)101, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت شبکه اجتماعی", false, null, "SocialMediaManagement" },
                    { (short)111, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت پلن", false, null, "PlanManagement" },
                    { (short)121, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت آیتم پلن", false, null, "PlanItemManagement" },
                    { (short)131, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت ویژگی نرم‌افزار", false, null, "OptionOfSoftwareManagement" },
                    { (short)141, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت مشتریان", false, null, "CustomerManagement" },
                    { (short)151, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت نظر مشتریان", false, null, "CustomerReviewManagement" },
                    { (short)161, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت مجوزها", false, null, "LicenseManagement" },
                    { (short)171, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت مخاطبان هدف", false, null, "TargetAudienceManagement" },
                    { (short)181, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت چرا ما", false, null, "WhyUsManagement" },
                    { (short)191, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت امکانات", false, null, "FeatureManagement" },
                    { (short)201, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت تخفیف", false, null, "DiscountManagement" },
                    { (short)211, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت رپورتاژ", false, null, "ReportageManagement" },
                    { (short)221, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت سرویس پیامک", false, null, "SmsProviderManagement" },
                    { (short)231, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت درگاه پرداخت", false, null, "PaymentGatewayManagement" },
                    { (short)241, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت نماد الکترونیک", false, null, "ElectronicSymbolManagement" },
                    { (short)251, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت هشدار سایت", false, null, "SiteAlertManagement" },
                    { (short)261, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت سفارش‌ها", false, null, "OrderManagement" },
                    { (short)271, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت کیف پول", false, null, "WalletManagement" },
                    { (short)281, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "گزارش‌های مالی", false, null, "FinancialReports" },
                    { (short)291, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش درباره ما", false, null, "UpdateAboutUs" },
                    { (short)301, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تنظیمات سایت", false, null, "UpdateSiteSettings" },
                    { (short)311, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مشترکین خبرنامه", false, null, "SubscribeList" },
                    { (short)321, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "گفت‌وگوی پشتیبانی", false, null, "SupportChat" },
                    { (short)331, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مرکز اعلان‌ها", false, null, "NotificationList" },
                    { (short)12, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست کاربران", false, (short)11, "UserList" },
                    { (short)13, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن کاربران", false, (short)11, "CreateUser" },
                    { (short)14, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش کاربران", false, (short)11, "UpdateUser" },
                    { (short)15, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی کاربران", false, (short)11, "DeleteOrRecoverUser" },
                    { (short)16, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "جزئیات کاربر", false, (short)11, "UserDetails" },
                    { (short)22, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست نقش", false, (short)21, "RoleList" },
                    { (short)23, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن نقش", false, (short)21, "CreateRole" },
                    { (short)24, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش نقش", false, (short)21, "UpdateRole" },
                    { (short)25, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی نقش", false, (short)21, "DeleteOrRecoverRole" },
                    { (short)26, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تعیین دسترسی نقش", false, (short)21, "SetPermissionToRole" },
                    { (short)27, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تعیین نقش کاربر", false, (short)21, "SetUserToRole" },
                    { (short)32, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست تیکت", false, (short)31, "TicketList" },
                    { (short)33, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن تیکت", false, (short)31, "CreateTicket" },
                    { (short)34, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش تیکت", false, (short)31, "UpdateTicket" },
                    { (short)35, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی تیکت", false, (short)31, "DeleteOrRecoverTicket" },
                    { (short)36, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "جزئیات تیکت", false, (short)31, "TicketDetails" },
                    { (short)37, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "بستن و بازکردن تیکت", false, (short)31, "ToggleCloseTicket" },
                    { (short)38, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت پیام تیکت", false, (short)31, "TicketMessageManagement" },
                    { (short)39, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ارسال پیام تیکت", false, (short)31, "CreateTicketMessage" },
                    { (short)42, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست اولویت تیکت", false, (short)41, "TicketPriorityList" },
                    { (short)43, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن اولویت تیکت", false, (short)41, "CreateTicketPriority" },
                    { (short)44, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش اولویت تیکت", false, (short)41, "UpdateTicketPriority" },
                    { (short)45, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی اولویت تیکت", false, (short)41, "DeleteOrRecoverTicketPriority" },
                    { (short)52, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست بلاگ", false, (short)51, "BlogList" },
                    { (short)53, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن بلاگ", false, (short)51, "CreateBlog" },
                    { (short)54, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش بلاگ", false, (short)51, "UpdateBlog" },
                    { (short)55, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی بلاگ", false, (short)51, "DeleteOrRecoverBlog" },
                    { (short)62, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست دسته‌بندی بلاگ", false, (short)61, "BlogCategoryList" },
                    { (short)63, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن دسته‌بندی بلاگ", false, (short)61, "CreateBlogCategory" },
                    { (short)64, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش دسته‌بندی بلاگ", false, (short)61, "UpdateBlogCategory" },
                    { (short)65, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی دسته‌بندی بلاگ", false, (short)61, "DeleteOrRecoverBlogCategory" },
                    { (short)72, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست سوالات متداول", false, (short)71, "FaqList" },
                    { (short)73, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن سوالات متداول", false, (short)71, "CreateFaq" },
                    { (short)74, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش سوالات متداول", false, (short)71, "UpdateFaq" },
                    { (short)75, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی سوالات متداول", false, (short)71, "DeleteOrRecoverFaq" },
                    { (short)82, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست پیام‌های تماس", false, (short)81, "ContactUsList" },
                    { (short)83, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش اطلاعات تماس", false, (short)81, "UpdateContactUsInformation" },
                    { (short)84, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "پاسخ به پیام", false, (short)81, "AnswerContactUs" },
                    { (short)85, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی پیام", false, (short)81, "DeleteOrRecoverContactUs" },
                    { (short)92, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست شغل", false, (short)91, "JobList" },
                    { (short)93, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن شغل", false, (short)91, "CreateJob" },
                    { (short)94, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش شغل", false, (short)91, "UpdateJob" },
                    { (short)95, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی شغل", false, (short)91, "DeleteOrRecoverJob" },
                    { (short)102, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست شبکه اجتماعی", false, (short)101, "SocialMediaList" },
                    { (short)103, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن شبکه اجتماعی", false, (short)101, "CreateSocialMedia" },
                    { (short)104, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش شبکه اجتماعی", false, (short)101, "UpdateSocialMedia" },
                    { (short)105, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی شبکه اجتماعی", false, (short)101, "DeleteOrRecoverSocialMedia" },
                    { (short)112, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست پلن", false, (short)111, "PlanList" },
                    { (short)113, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن پلن", false, (short)111, "CreatePlan" },
                    { (short)114, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش پلن", false, (short)111, "UpdatePlan" },
                    { (short)115, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی پلن", false, (short)111, "DeleteOrRecoverPlan" },
                    { (short)122, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست آیتم پلن", false, (short)121, "PlanItemList" },
                    { (short)123, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن آیتم پلن", false, (short)121, "CreatePlanItem" },
                    { (short)124, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش آیتم پلن", false, (short)121, "UpdatePlanItem" },
                    { (short)125, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی آیتم پلن", false, (short)121, "DeleteOrRecoverPlanItem" },
                    { (short)126, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست ویژگی‌های آیتم", false, (short)121, "OptionOfPlanItemList" },
                    { (short)127, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن ویژگی به آیتم", false, (short)121, "CreateOptionOfPlanItem" },
                    { (short)128, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش ویژگی آیتم", false, (short)121, "UpdateOptionOfPlanItem" },
                    { (short)129, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی ویژگی آیتم", false, (short)121, "DeleteOrRecoverOptionOfPlanItem" },
                    { (short)132, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست ویژگی نرم‌افزار", false, (short)131, "OptionOfSoftwareList" },
                    { (short)133, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن ویژگی نرم‌افزار", false, (short)131, "CreateOptionOfSoftware" },
                    { (short)134, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش ویژگی نرم‌افزار", false, (short)131, "UpdateOptionOfSoftware" },
                    { (short)135, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی ویژگی نرم‌افزار", false, (short)131, "DeleteOrRecoverOptionOfSoftware" },
                    { (short)142, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست مشتریان", false, (short)141, "CustomerList" },
                    { (short)143, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن مشتریان", false, (short)141, "CreateCustomer" },
                    { (short)144, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش مشتریان", false, (short)141, "UpdateCustomer" },
                    { (short)145, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی مشتریان", false, (short)141, "DeleteOrRecoverCustomer" },
                    { (short)152, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست نظر مشتریان", false, (short)151, "CustomerReviewList" },
                    { (short)153, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن نظر مشتریان", false, (short)151, "CreateCustomerReview" },
                    { (short)154, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش نظر مشتریان", false, (short)151, "UpdateCustomerReview" },
                    { (short)155, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی نظر مشتریان", false, (short)151, "DeleteOrRecoverCustomerReview" },
                    { (short)162, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست مجوزها", false, (short)161, "LicenseList" },
                    { (short)163, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن مجوزها", false, (short)161, "CreateLicense" },
                    { (short)164, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش مجوزها", false, (short)161, "UpdateLicense" },
                    { (short)165, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی مجوزها", false, (short)161, "DeleteOrRecoverLicense" },
                    { (short)172, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست مخاطبان هدف", false, (short)171, "TargetAudienceList" },
                    { (short)173, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن مخاطبان هدف", false, (short)171, "CreateTargetAudience" },
                    { (short)174, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش مخاطبان هدف", false, (short)171, "UpdateTargetAudience" },
                    { (short)175, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی مخاطبان هدف", false, (short)171, "DeleteOrRecoverTargetAudience" },
                    { (short)182, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست چرا ما", false, (short)181, "WhyUsList" },
                    { (short)183, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن چرا ما", false, (short)181, "CreateWhyUs" },
                    { (short)184, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش چرا ما", false, (short)181, "UpdateWhyUs" },
                    { (short)185, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی چرا ما", false, (short)181, "DeleteOrRecoverWhyUs" },
                    { (short)192, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست امکانات", false, (short)191, "FeatureList" },
                    { (short)193, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن امکانات", false, (short)191, "CreateFeature" },
                    { (short)194, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش امکانات", false, (short)191, "UpdateFeature" },
                    { (short)195, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی امکانات", false, (short)191, "DeleteOrRecoverFeature" },
                    { (short)202, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست تخفیف", false, (short)201, "DiscountList" },
                    { (short)203, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن تخفیف", false, (short)201, "CreateDiscount" },
                    { (short)204, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش تخفیف", false, (short)201, "UpdateDiscount" },
                    { (short)205, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی تخفیف", false, (short)201, "DeleteOrRecoverDiscount" },
                    { (short)212, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست رپورتاژ", false, (short)211, "ReportageList" },
                    { (short)213, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن رپورتاژ", false, (short)211, "CreateReportage" },
                    { (short)214, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش رپورتاژ", false, (short)211, "UpdateReportage" },
                    { (short)215, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی رپورتاژ", false, (short)211, "DeleteOrRecoverReportage" },
                    { (short)222, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست سرویس پیامک", false, (short)221, "SmsProviderList" },
                    { (short)223, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن سرویس پیامک", false, (short)221, "CreateSmsProvider" },
                    { (short)224, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش سرویس پیامک", false, (short)221, "UpdateSmsProvider" },
                    { (short)225, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی سرویس پیامک", false, (short)221, "DeleteOrRecoverSmsProvider" },
                    { (short)232, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست درگاه پرداخت", false, (short)231, "PaymentGatewayList" },
                    { (short)233, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن درگاه پرداخت", false, (short)231, "CreatePaymentGateway" },
                    { (short)234, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش درگاه پرداخت", false, (short)231, "UpdatePaymentGateway" },
                    { (short)235, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی درگاه پرداخت", false, (short)231, "DeleteOrRecoverPaymentGateway" },
                    { (short)242, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست نماد الکترونیک", false, (short)241, "ElectronicSymbolList" },
                    { (short)243, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن نماد الکترونیک", false, (short)241, "CreateElectronicSymbol" },
                    { (short)244, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش نماد الکترونیک", false, (short)241, "UpdateElectronicSymbol" },
                    { (short)245, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی نماد الکترونیک", false, (short)241, "DeleteOrRecoverElectronicSymbol" },
                    { (short)252, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست هشدار سایت", false, (short)251, "SiteAlertList" },
                    { (short)253, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "افزودن هشدار سایت", false, (short)251, "CreateSiteAlert" },
                    { (short)254, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ویرایش هشدار سایت", false, (short)251, "UpdateSiteAlert" },
                    { (short)255, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی هشدار سایت", false, (short)251, "DeleteOrRecoverSiteAlert" },
                    { (short)262, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست و جزئیات سفارش", false, (short)261, "OrderList" },
                    { (short)272, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست تراکنش‌ها", false, (short)271, "WalletTransactionList" },
                    { (short)273, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ثبت تراکنش دستی", false, (short)271, "CreateWalletTransaction" },
                    { (short)274, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تغییر وضعیت تراکنش", false, (short)271, "ChangeWalletTransactionStatus" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { (short)1, (short)1 },
                    { (short)11, (short)1 },
                    { (short)21, (short)1 },
                    { (short)31, (short)1 },
                    { (short)41, (short)1 },
                    { (short)51, (short)1 },
                    { (short)61, (short)1 },
                    { (short)71, (short)1 },
                    { (short)81, (short)1 },
                    { (short)91, (short)1 },
                    { (short)101, (short)1 },
                    { (short)111, (short)1 },
                    { (short)121, (short)1 },
                    { (short)131, (short)1 },
                    { (short)141, (short)1 },
                    { (short)151, (short)1 },
                    { (short)161, (short)1 },
                    { (short)171, (short)1 },
                    { (short)181, (short)1 },
                    { (short)191, (short)1 },
                    { (short)201, (short)1 },
                    { (short)211, (short)1 },
                    { (short)221, (short)1 },
                    { (short)231, (short)1 },
                    { (short)241, (short)1 },
                    { (short)251, (short)1 },
                    { (short)261, (short)1 },
                    { (short)271, (short)1 },
                    { (short)281, (short)1 },
                    { (short)291, (short)1 },
                    { (short)301, (short)1 },
                    { (short)311, (short)1 },
                    { (short)321, (short)1 },
                    { (short)331, (short)1 },
                    { (short)12, (short)1 },
                    { (short)13, (short)1 },
                    { (short)14, (short)1 },
                    { (short)15, (short)1 },
                    { (short)16, (short)1 },
                    { (short)22, (short)1 },
                    { (short)23, (short)1 },
                    { (short)24, (short)1 },
                    { (short)25, (short)1 },
                    { (short)26, (short)1 },
                    { (short)27, (short)1 },
                    { (short)32, (short)1 },
                    { (short)33, (short)1 },
                    { (short)34, (short)1 },
                    { (short)35, (short)1 },
                    { (short)36, (short)1 },
                    { (short)37, (short)1 },
                    { (short)38, (short)1 },
                    { (short)39, (short)1 },
                    { (short)42, (short)1 },
                    { (short)43, (short)1 },
                    { (short)44, (short)1 },
                    { (short)45, (short)1 },
                    { (short)52, (short)1 },
                    { (short)53, (short)1 },
                    { (short)54, (short)1 },
                    { (short)55, (short)1 },
                    { (short)62, (short)1 },
                    { (short)63, (short)1 },
                    { (short)64, (short)1 },
                    { (short)65, (short)1 },
                    { (short)72, (short)1 },
                    { (short)73, (short)1 },
                    { (short)74, (short)1 },
                    { (short)75, (short)1 },
                    { (short)82, (short)1 },
                    { (short)83, (short)1 },
                    { (short)84, (short)1 },
                    { (short)85, (short)1 },
                    { (short)92, (short)1 },
                    { (short)93, (short)1 },
                    { (short)94, (short)1 },
                    { (short)95, (short)1 },
                    { (short)102, (short)1 },
                    { (short)103, (short)1 },
                    { (short)104, (short)1 },
                    { (short)105, (short)1 },
                    { (short)112, (short)1 },
                    { (short)113, (short)1 },
                    { (short)114, (short)1 },
                    { (short)115, (short)1 },
                    { (short)122, (short)1 },
                    { (short)123, (short)1 },
                    { (short)124, (short)1 },
                    { (short)125, (short)1 },
                    { (short)126, (short)1 },
                    { (short)127, (short)1 },
                    { (short)128, (short)1 },
                    { (short)129, (short)1 },
                    { (short)132, (short)1 },
                    { (short)133, (short)1 },
                    { (short)134, (short)1 },
                    { (short)135, (short)1 },
                    { (short)142, (short)1 },
                    { (short)143, (short)1 },
                    { (short)144, (short)1 },
                    { (short)145, (short)1 },
                    { (short)152, (short)1 },
                    { (short)153, (short)1 },
                    { (short)154, (short)1 },
                    { (short)155, (short)1 },
                    { (short)162, (short)1 },
                    { (short)163, (short)1 },
                    { (short)164, (short)1 },
                    { (short)165, (short)1 },
                    { (short)172, (short)1 },
                    { (short)173, (short)1 },
                    { (short)174, (short)1 },
                    { (short)175, (short)1 },
                    { (short)182, (short)1 },
                    { (short)183, (short)1 },
                    { (short)184, (short)1 },
                    { (short)185, (short)1 },
                    { (short)192, (short)1 },
                    { (short)193, (short)1 },
                    { (short)194, (short)1 },
                    { (short)195, (short)1 },
                    { (short)202, (short)1 },
                    { (short)203, (short)1 },
                    { (short)204, (short)1 },
                    { (short)205, (short)1 },
                    { (short)212, (short)1 },
                    { (short)213, (short)1 },
                    { (short)214, (short)1 },
                    { (short)215, (short)1 },
                    { (short)222, (short)1 },
                    { (short)223, (short)1 },
                    { (short)224, (short)1 },
                    { (short)225, (short)1 },
                    { (short)232, (short)1 },
                    { (short)233, (short)1 },
                    { (short)234, (short)1 },
                    { (short)235, (short)1 },
                    { (short)242, (short)1 },
                    { (short)243, (short)1 },
                    { (short)244, (short)1 },
                    { (short)245, (short)1 },
                    { (short)252, (short)1 },
                    { (short)253, (short)1 },
                    { (short)254, (short)1 },
                    { (short)255, (short)1 },
                    { (short)262, (short)1 },
                    { (short)272, (short)1 },
                    { (short)273, (short)1 },
                    { (short)274, (short)1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)1, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)11, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)12, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)13, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)14, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)15, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)16, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)21, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)22, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)23, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)24, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)25, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)26, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)27, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)31, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)32, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)33, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)34, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)35, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)36, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)37, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)38, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)39, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)41, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)42, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)43, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)44, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)45, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)51, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)52, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)53, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)54, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)55, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)61, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)62, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)63, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)64, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)65, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)71, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)72, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)73, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)74, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)75, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)81, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)82, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)83, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)84, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)85, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)91, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)92, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)93, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)94, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)95, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)101, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)102, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)103, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)104, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)105, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)111, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)112, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)113, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)114, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)115, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)121, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)122, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)123, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)124, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)125, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)126, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)127, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)128, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)129, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)131, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)132, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)133, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)134, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)135, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)141, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)142, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)143, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)144, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)145, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)151, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)152, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)153, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)154, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)155, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)161, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)162, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)163, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)164, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)165, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)171, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)172, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)173, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)174, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)175, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)181, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)182, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)183, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)184, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)185, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)191, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)192, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)193, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)194, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)195, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)201, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)202, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)203, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)204, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)205, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)211, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)212, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)213, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)214, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)215, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)221, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)222, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)223, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)224, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)225, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)231, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)232, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)233, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)234, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)235, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)241, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)242, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)243, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)244, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)245, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)251, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)252, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)253, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)254, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)255, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)261, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)262, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)271, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)272, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)273, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)274, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)281, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)291, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)301, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)311, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)321, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)331, (short)1 });

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)1);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)12);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)13);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)14);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)15);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)16);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)22);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)23);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)24);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)25);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)26);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)27);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)32);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)33);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)34);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)35);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)36);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)37);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)38);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)39);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)42);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)43);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)44);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)45);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)52);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)53);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)54);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)55);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)62);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)63);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)64);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)65);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)72);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)73);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)74);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)75);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)82);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)83);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)84);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)85);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)92);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)93);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)94);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)95);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)102);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)103);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)104);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)105);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)112);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)113);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)114);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)115);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)122);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)123);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)124);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)125);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)126);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)127);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)128);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)129);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)132);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)133);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)134);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)135);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)142);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)143);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)144);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)145);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)152);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)153);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)154);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)155);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)162);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)163);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)164);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)165);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)172);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)173);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)174);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)175);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)182);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)183);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)184);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)185);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)192);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)193);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)194);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)195);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)202);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)203);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)204);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)205);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)212);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)213);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)214);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)215);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)222);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)223);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)224);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)225);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)232);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)233);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)234);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)235);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)242);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)243);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)244);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)245);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)252);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)253);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)254);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)255);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)262);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)272);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)273);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)274);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)281);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)291);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)301);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)311);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)321);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)331);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)11);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)21);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)31);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)41);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)51);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)61);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)71);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)81);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)91);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)101);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)111);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)121);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)131);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)141);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)151);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)161);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)171);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)181);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)191);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)201);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)211);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)221);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)231);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)241);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)251);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)261);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)271);
        }
    }
}
