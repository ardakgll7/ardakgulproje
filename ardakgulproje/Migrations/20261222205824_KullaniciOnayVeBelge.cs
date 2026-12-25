using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ardakgulproje.Migrations
{
    /// <inheritdoc />
    public partial class KullaniciOnayVeBelge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BelgeAdi",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BelgeYolu",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BelgeYuklenmeTarihi",
                table: "Kullanicilar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OnayDurumu",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BelgeAdi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "BelgeYolu",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "BelgeYuklenmeTarihi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "OnayDurumu",
                table: "Kullanicilar");
        }
    }
}
