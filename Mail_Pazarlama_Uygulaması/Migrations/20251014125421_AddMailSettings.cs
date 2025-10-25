using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mail_Pazarlama_Uygulaması.Migrations
{
    /// <inheritdoc />
    public partial class AddMailSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MailSettings",
                table: "MailSettings");

            migrationBuilder.RenameTable(
                name: "MailSettings",
                newName: "mail_settings");

            migrationBuilder.RenameColumn(
                name: "Port",
                table: "mail_settings",
                newName: "port");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "mail_settings",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "mail_settings",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "mail_settings",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UseSSL",
                table: "mail_settings",
                newName: "use_ssl");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "mail_settings",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "SmtpServer",
                table: "mail_settings",
                newName: "smtp_server");

            migrationBuilder.AlterColumn<string>(
                name: "password",
                table: "mail_settings",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "mail_settings",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "mail_settings",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<string>(
                name: "smtp_server",
                table: "mail_settings",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "mail_settings",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "mail_settings",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "sender_name",
                table: "mail_settings",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_mail_settings",
                table: "mail_settings",
                column: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_mail_settings",
                table: "mail_settings");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "mail_settings");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "mail_settings");

            migrationBuilder.DropColumn(
                name: "sender_name",
                table: "mail_settings");

            migrationBuilder.RenameTable(
                name: "mail_settings",
                newName: "MailSettings");

            migrationBuilder.RenameColumn(
                name: "port",
                table: "MailSettings",
                newName: "Port");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "MailSettings",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "MailSettings",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "MailSettings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "use_ssl",
                table: "MailSettings",
                newName: "UseSSL");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "MailSettings",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "smtp_server",
                table: "MailSettings",
                newName: "SmtpServer");

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "MailSettings",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "MailSettings",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "MailSettings",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SmtpServer",
                table: "MailSettings",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MailSettings",
                table: "MailSettings",
                column: "Id");
        }
    }
}
