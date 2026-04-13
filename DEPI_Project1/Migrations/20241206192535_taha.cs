using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DEPI_Project1.Migrations
{
    /// <inheritdoc />
    public partial class taha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1f513f89-741d-4a89-8b96-d4bc431afa7f");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4dc2c21d-c24c-4958-8e38-c12d64e421b7");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "50c173e3-a109-445f-b746-02eeb93c5952");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b4934088-ff21-4cf8-a030-e57cc629ee73");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2f8637f4-1043-4eec-bfe5-5fcbf3884c6c", "ADMIN", "Admin", "ADMIN" },
                    { "4d86877f-1098-4284-af6b-2e4a728e0a7e", "INSTRUCTOR", "Instructor", "INSTRUCTOR" },
                    { "c8eeec92-eec7-4be9-be9b-7e7a08e3c530", "STUDENT", "Student", "STUDENT" },
                    { "d79bd878-61f4-4cbc-9f07-80bcda5aa0d3", "USER", "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2f8637f4-1043-4eec-bfe5-5fcbf3884c6c");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4d86877f-1098-4284-af6b-2e4a728e0a7e");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c8eeec92-eec7-4be9-be9b-7e7a08e3c530");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d79bd878-61f4-4cbc-9f07-80bcda5aa0d3");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1f513f89-741d-4a89-8b96-d4bc431afa7f", "INSTRUCTOR", "Instructor", "INSTRUCTOR" },
                    { "4dc2c21d-c24c-4958-8e38-c12d64e421b7", "USER", "User", "USER" },
                    { "50c173e3-a109-445f-b746-02eeb93c5952", "ADMIN", "Admin", "ADMIN" },
                    { "b4934088-ff21-4cf8-a030-e57cc629ee73", "STUDENT", "Student", "STUDENT" }
                });
        }
    }
}
