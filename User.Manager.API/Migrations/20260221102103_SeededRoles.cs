using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace User.Manager.API.Migrations
{
    /// <inheritdoc />
    public partial class SeededRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "b24d26d9-168a-4255-88ba-52a651f2f41d", "1", "Admin", "ADMIN" },
                    { "cd0ea7aa-1297-4f91-b31b-e658c9c737fe", "3", "HR", "HR" },
                    { "dc27ea71-cc94-4970-b36b-1c810cc1dced", "2", "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b24d26d9-168a-4255-88ba-52a651f2f41d");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cd0ea7aa-1297-4f91-b31b-e658c9c737fe");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "dc27ea71-cc94-4970-b36b-1c810cc1dced");
        }
    }
}
