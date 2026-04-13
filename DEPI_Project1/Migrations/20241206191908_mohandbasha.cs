using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DEPI_Project1.Migrations
{
    /// <inheritdoc />
    public partial class mohandbasha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "10b3d56e-ede1-4b7a-ad7f-1258bb3e9575");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "27060f75-327e-4fa5-9b37-2faaac802bd4");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6a554104-65f0-414b-a970-c565d7c4f49d");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fd146ca2-e020-48c6-82eb-892519a8779d");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "10b3d56e-ede1-4b7a-ad7f-1258bb3e9575", "STUDENT", "Student", "STUDENT" },
                    { "27060f75-327e-4fa5-9b37-2faaac802bd4", "USER", "User", "USER" },
                    { "6a554104-65f0-414b-a970-c565d7c4f49d", "INSTRUCTOR", "Instructor", "INSTRUCTOR" },
                    { "fd146ca2-e020-48c6-82eb-892519a8779d", "ADMIN", "Admin", "ADMIN" }
                });
        }
    }
}
