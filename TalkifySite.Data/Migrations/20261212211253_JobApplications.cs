using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class JobApplications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JobForms_JobOpportunityId",
                table: "JobForms");

            migrationBuilder.InsertData(
                table: "CaptchaSettings",
                columns: new[] { "Id", "CaptchaSection", "CaptchaType", "CreatedDate", "DeletedDate", "IsDeleted" },
                values: new object[] { (short)6, 5, 3, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "DisplayName", "IsDeleted", "ParentId", "UniqueName" },
                values: new object[,]
                {
                    { (short)96, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست درخواست‌های همکاری", false, (short)91, "JobApplicationList" },
                    { (short)97, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حذف و بازیابی درخواست همکاری", false, (short)91, "DeleteOrRecoverJobApplication" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { (short)96, (short)1 },
                    { (short)97, (short)1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobForms_JobOpportunityId_PhoneNumber",
                table: "JobForms",
                columns: new[] { "JobOpportunityId", "PhoneNumber" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JobForms_JobOpportunityId_PhoneNumber",
                table: "JobForms");

            migrationBuilder.DeleteData(
                table: "CaptchaSettings",
                keyColumn: "Id",
                keyValue: (short)6);

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)96, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)97, (short)1 });

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)96);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)97);

            migrationBuilder.CreateIndex(
                name: "IX_JobForms_JobOpportunityId",
                table: "JobForms",
                column: "JobOpportunityId");
        }
    }
}
