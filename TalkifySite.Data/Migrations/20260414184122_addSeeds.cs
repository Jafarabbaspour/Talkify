using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class addSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "About",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Image", "IsDeleted", "Text", "TextForFooter", "Title", "Video" },
                values: new object[] { 1, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "nothing", "", "تاکیفای", null });

            migrationBuilder.InsertData(
                table: "ContactInfo",
                columns: new[] { "Id", "Address", "CreatedDate", "DeletedDate", "Email", "IsDeleted", "PhoneNumber", "TimeToContact" },
                values: new object[] { 1, null, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, false, "09389595455", "12:00" });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IsDeleted", "Name" },
                values: new object[] { (short)1, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, "ادمین" });

            migrationBuilder.InsertData(
                table: "Settings",
                columns: new[] { "Id", "Copyright", "CountOfCustomers", "CreatedDate", "DeletedDate", "Favicon", "IsDeleted", "Logo", "MainPageImage", "Rules", "SiteName", "Slogan" },
                values: new object[] { 1, "copyright", 2, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "default-jobListImage.jpg", false, "default-jobListImage.jpg", null, "Rules", "Default", null });

            migrationBuilder.InsertData(
                table: "SmsProviders",
                columns: new[] { "Id", "ApiKey", "CreatedDate", "DeletedDate", "IsDefault", "IsDeleted", "Type" },
                values: new object[] { (byte)1, "6AC5E403-C244-49B9-A497-E0436649FBBB", new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, false, 1 });

            migrationBuilder.InsertData(
                table: "TicketPriorities",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "IsDeleted", "Title" },
                values: new object[,]
                {
                    { (short)1, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, "زیاد" },
                    { (short)2, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, "متوسط" },
                    { (short)3, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, "کم" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "About",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ContactInfo",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: (short)1);

            migrationBuilder.DeleteData(
                table: "Settings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SmsProviders",
                keyColumn: "Id",
                keyValue: (byte)1);

            migrationBuilder.DeleteData(
                table: "TicketPriorities",
                keyColumn: "Id",
                keyValue: (short)1);

            migrationBuilder.DeleteData(
                table: "TicketPriorities",
                keyColumn: "Id",
                keyValue: (short)2);

            migrationBuilder.DeleteData(
                table: "TicketPriorities",
                keyColumn: "Id",
                keyValue: (short)3);
        }
    }
}
