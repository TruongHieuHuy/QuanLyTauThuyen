using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class AddIdNguoiDungToNhaCungCap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "NhaCungCaps");

            migrationBuilder.AddColumn<int>(
                name: "IdNguoiDung",
                table: "NhaCungCaps",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdNguoiDung",
                table: "NhaCungCaps");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "NhaCungCaps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "NhaCungCaps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
