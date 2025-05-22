using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class TenMigrationMoi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_NguoiDungIdNguoiDung1",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung1",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "NguoiDungIdNguoiDung1",
                table: "ThuyenViens");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens",
                column: "IdNguoiDung_ThuyenVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungIdNguoiDung1",
                table: "ThuyenViens",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens",
                column: "IdNguoiDung_ThuyenVien",
                unique: true,
                filter: "[IdNguoiDung_ThuyenVien] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung1",
                table: "ThuyenViens",
                column: "NguoiDungIdNguoiDung1");

            migrationBuilder.AddForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_NguoiDungIdNguoiDung1",
                table: "ThuyenViens",
                column: "NguoiDungIdNguoiDung1",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung");
        }
    }
}
