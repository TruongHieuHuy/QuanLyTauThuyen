using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHinhAnhThuyenVienToVarbinary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HinhAnhThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.AddColumn<byte[]>(
                name: "HinhAnhThuyenVien",
                table: "ThuyenViens",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HinhAnhThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.AddColumn<string>(
                name: "HinhAnhThuyenVien",
                table: "ThuyenViens",
                type: "varchar(max)",
                nullable: true);
        }
    }
}
