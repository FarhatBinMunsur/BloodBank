using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BloodBankBackend.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNotificationSenderId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_DonorId",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "DonorId",
                table: "Notifications",
                newName: "SenderId");

            migrationBuilder.RenameIndex(
                name: "IX_Notifications_DonorId",
                table: "Notifications",
                newName: "IX_Notifications_SenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_SenderId",
                table: "Notifications",
                column: "SenderId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_SenderId",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "SenderId",
                table: "Notifications",
                newName: "DonorId");

            migrationBuilder.RenameIndex(
                name: "IX_Notifications_SenderId",
                table: "Notifications",
                newName: "IX_Notifications_DonorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_DonorId",
                table: "Notifications",
                column: "DonorId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
