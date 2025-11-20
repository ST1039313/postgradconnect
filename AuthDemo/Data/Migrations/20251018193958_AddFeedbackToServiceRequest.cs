using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFeedbackToServiceRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedbackFileName",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "FeedbackFileName",
                table: "ServiceRequests");
        }
    }
}
