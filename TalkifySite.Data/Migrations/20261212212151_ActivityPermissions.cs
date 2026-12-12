using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalkifySite.Data.Migrations
{
    /// <inheritdoc />
    public partial class ActivityPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "DisplayName", "IsDeleted", "ParentId", "UniqueName" },
                values: new object[,]
                {
                    { (short)361, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مدیریت فعالیت کاربران", false, null, "UserActivityManagement" },
                    { (short)362, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست فعالیت کاربران", false, (short)361, "UserActivityList" },
                    { (short)363, new DateTime(1988, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "جزئیات فعالیت کاربر", false, (short)361, "UserActivityDetail" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissionMappings",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { (short)361, (short)1 },
                    { (short)362, (short)1 },
                    { (short)363, (short)1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)361, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)362, (short)1 });

            migrationBuilder.DeleteData(
                table: "RolePermissionMappings",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { (short)363, (short)1 });

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)362);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)363);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: (short)361);
        }
    }
}
