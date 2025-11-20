using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthDemo.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedConsultantId",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "AssignedConsultantName",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "ServiceRequests");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Consultants",
                newName: "FullName");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ConsultantId",
                table: "ServiceRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Consultants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_ConsultantId",
                table: "ServiceRequests",
                column: "ConsultantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Consultants_ConsultantId",
                table: "ServiceRequests",
                column: "ConsultantId",
                principalTable: "Consultants",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Consultants_ConsultantId",
                table: "ServiceRequests");

            migrationBuilder.DropIndex(
                name: "IX_ServiceRequests_ConsultantId",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "ConsultantId",
                table: "ServiceRequests");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "Consultants");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Consultants",
                newName: "Name");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedConsultantId",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedConsultantName",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentId",
                table: "ServiceRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
