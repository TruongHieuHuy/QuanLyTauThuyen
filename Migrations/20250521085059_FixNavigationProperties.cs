using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class FixNavigationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiDung_ChuTau",
                table: "ConTaus");

            migrationBuilder.DropForeignKey(
                name: "FK_ConTaus_NguoiDungs_NguoiDungIdNguoiDung",
                table: "ConTaus");

            migrationBuilder.DropForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.DropForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_NguoiDungIdNguoiDung",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_ConTaus_NguoiDungIdNguoiDung",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "NguoiDungIdNguoiDung",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "NgayTao",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "NguoiDungIdNguoiDung",
                table: "ConTaus");

            migrationBuilder.AddForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiDung_ChuTau",
                table: "ConTaus",
                column: "IdNguoiDung_ChuTau",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens",
                column: "IdNguoiDung_ThuyenVien",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiDung_ChuTau",
                table: "ConTaus");

            migrationBuilder.DropForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungIdNguoiDung",
                table: "ThuyenViens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTao",
                table: "NguoiDungs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungIdNguoiDung",
                table: "ConTaus",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung",
                table: "ThuyenViens",
                column: "NguoiDungIdNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_ConTaus_NguoiDungIdNguoiDung",
                table: "ConTaus",
                column: "NguoiDungIdNguoiDung");

            migrationBuilder.AddForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiDung_ChuTau",
                table: "ConTaus",
                column: "IdNguoiDung_ChuTau",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConTaus_NguoiDungs_NguoiDungIdNguoiDung",
                table: "ConTaus",
                column: "NguoiDungIdNguoiDung",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung");

            migrationBuilder.AddForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens",
                column: "IdNguoiDung_ThuyenVien",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_NguoiDungIdNguoiDung",
                table: "ThuyenViens",
                column: "NguoiDungIdNguoiDung",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung");
        }
    }
}
