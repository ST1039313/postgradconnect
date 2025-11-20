using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthDemo.Data.Migrations
{
    /// <inheritdoc />
    public partial class Addassign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Consultants",
                columns: new[] { "Id", "Department", "FullName" },
                values: new object[,]
                {
                    { 1, "IT Services", "John Doe" },
                    { 2, "Student Affairs", "Jane Smith" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Consultants",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Consultants",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
