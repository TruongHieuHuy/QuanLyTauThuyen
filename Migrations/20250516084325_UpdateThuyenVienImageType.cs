using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class UpdateThuyenVienImageType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HinhAnhTau",
                table: "ConTaus");

            migrationBuilder.AddColumn<byte[]>(
                name: "HinhAnhTau",
                table: "ConTaus",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HopDongLaoDongs",
                columns: table => new
                {
                    IdHopDong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdThuyenVien = table.Column<int>(type: "int", nullable: false),
                    IdNguoiDung = table.Column<int>(type: "int", nullable: false),
                    SoHopDong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgayKy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHieuLuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoaiHopDong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AnhHopDong = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    GhiChuHopDong = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayTaoBangGhi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HopDongLaoDongs", x => x.IdHopDong);
                    table.ForeignKey(
                        name: "FK_HopDongLaoDongs_NguoiDungs_IdNguoiDung",
                        column: x => x.IdNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "IdNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HopDongLaoDongs_ThuyenViens_IdThuyenVien",
                        column: x => x.IdThuyenVien,
                        principalTable: "ThuyenViens",
                        principalColumn: "IdThuyenVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HopDongLaoDongs_IdNguoiDung",
                table: "HopDongLaoDongs",
                column: "IdNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_HopDongLaoDongs_IdThuyenVien",
                table: "HopDongLaoDongs",
                column: "IdThuyenVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HopDongLaoDongs");

            migrationBuilder.DropColumn(
                name: "HinhAnhTau",
                table: "ConTaus");

            migrationBuilder.AddColumn<string>(
                name: "HinhAnhTau",
                table: "ConTaus",
                type: "varchar(max)",
                nullable: true);
        }
    }
}
