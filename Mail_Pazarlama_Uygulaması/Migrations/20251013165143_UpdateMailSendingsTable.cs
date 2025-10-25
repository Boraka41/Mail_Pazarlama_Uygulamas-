using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mail_Pazarlama_Uygulaması.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMailSendingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "MailSendings",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "MailSendings",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ErrorMessage",
                table: "MailSendings",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "RecipientEmail",
                table: "MailSendings",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "MailSendings",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "MailSendings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MailSendings_UserId",
                table: "MailSendings",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MailSendings_Users_UserId",
                table: "MailSendings",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MailSendings_Users_UserId",
                table: "MailSendings");

            migrationBuilder.DropIndex(
                name: "IX_MailSendings_UserId",
                table: "MailSendings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "MailSendings");

            migrationBuilder.DropColumn(
                name: "ErrorMessage",
                table: "MailSendings");

            migrationBuilder.DropColumn(
                name: "RecipientEmail",
                table: "MailSendings");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "MailSendings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MailSendings");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "MailSendings",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
