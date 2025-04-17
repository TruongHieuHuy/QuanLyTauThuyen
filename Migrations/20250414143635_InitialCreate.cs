using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChucVus",
                columns: table => new
                {
                    IdChucVu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChucVu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChucVus", x => x.IdChucVu);
                });

            migrationBuilder.CreateTable(
                name: "ConTaus",
                columns: table => new
                {
                    IdTau = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSoTau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenChuTau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CongSuatMay = table.Column<int>(type: "int", nullable: true),
                    ChieuDai = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NgayDangKiem = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Trangthai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConTaus", x => x.IdTau);
                });

            migrationBuilder.CreateTable(
                name: "NhaCungCaps",
                columns: table => new
                {
                    IdNCC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNcc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Diachi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaCungCaps", x => x.IdNCC);
                });

            migrationBuilder.CreateTable(
                name: "NhaThuMuas",
                columns: table => new
                {
                    IdNTM = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNTM = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Diachi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaThuMuas", x => x.IdNTM);
                });

            migrationBuilder.CreateTable(
                name: "PhanLoais",
                columns: table => new
                {
                    IdPhanLoai = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenPhanLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanLoais", x => x.IdPhanLoai);
                });

            migrationBuilder.CreateTable(
                name: "Thuysans",
                columns: table => new
                {
                    IdThuysan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tenthuysan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DuongDanHinhAnh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Thuysans", x => x.IdThuysan);
                });

            migrationBuilder.CreateTable(
                name: "VaiTros",
                columns: table => new
                {
                    IdVaiTro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTros", x => x.IdVaiTro);
                });

            migrationBuilder.CreateTable(
                name: "ThuyenViens",
                columns: table => new
                {
                    IdThuyenVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaThuyenVien = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenThuyenVien = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdChucVu = table.Column<int>(type: "int", nullable: true),
                    CCCD = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DuongDanHinhAnh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThuyenViens", x => x.IdThuyenVien);
                    table.ForeignKey(
                        name: "FK_ThuyenViens_ChucVus_IdChucVu",
                        column: x => x.IdChucVu,
                        principalTable: "ChucVus",
                        principalColumn: "IdChucVu");
                });

            migrationBuilder.CreateTable(
                name: "GiayPheps",
                columns: table => new
                {
                    IdGiayPhep = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenGiayPhep = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdTau = table.Column<int>(type: "int", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ngayhethan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DuongDanHinhAnh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiayPheps", x => x.IdGiayPhep);
                    table.ForeignKey(
                        name: "FK_GiayPheps_ConTaus_IdTau",
                        column: x => x.IdTau,
                        principalTable: "ConTaus",
                        principalColumn: "IdTau",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    IdNguoiDung = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IdVaiTro = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.IdNguoiDung);
                    table.ForeignKey(
                        name: "FK_NguoiDungs_VaiTros_IdVaiTro",
                        column: x => x.IdVaiTro,
                        principalTable: "VaiTros",
                        principalColumn: "IdVaiTro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChuyenDis",
                columns: table => new
                {
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayDi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayVe = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdGiayPhep = table.Column<int>(type: "int", nullable: true),
                    IdTau = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuyenDis", x => x.IdChuyenDi);
                    table.ForeignKey(
                        name: "FK_ChuyenDis_ConTaus_IdTau",
                        column: x => x.IdTau,
                        principalTable: "ConTaus",
                        principalColumn: "IdTau",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChuyenDis_GiayPheps_IdGiayPhep",
                        column: x => x.IdGiayPhep,
                        principalTable: "GiayPheps",
                        principalColumn: "IdGiayPhep");
                });

            migrationBuilder.CreateTable(
                name: "ChiTietChuyenDis",
                columns: table => new
                {
                    IdChiTietChuyenDi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false),
                    IdThuyenVien = table.Column<int>(type: "int", nullable: false),
                    ViTri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietChuyenDis", x => x.IdChiTietChuyenDi);
                    table.ForeignKey(
                        name: "FK_ChiTietChuyenDis_ChuyenDis_IdChuyenDi",
                        column: x => x.IdChuyenDi,
                        principalTable: "ChuyenDis",
                        principalColumn: "IdChuyenDi",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietChuyenDis_ThuyenViens_IdThuyenVien",
                        column: x => x.IdThuyenVien,
                        principalTable: "ThuyenViens",
                        principalColumn: "IdThuyenVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhieuChis",
                columns: table => new
                {
                    IdPhieuChi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNCC = table.Column<int>(type: "int", nullable: true),
                    IdChuyenDi = table.Column<int>(type: "int", nullable: true),
                    IdPhanLoai = table.Column<int>(type: "int", nullable: true),
                    Ngay = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuChis", x => x.IdPhieuChi);
                    table.ForeignKey(
                        name: "FK_PhieuChis_ChuyenDis_IdChuyenDi",
                        column: x => x.IdChuyenDi,
                        principalTable: "ChuyenDis",
                        principalColumn: "IdChuyenDi");
                    table.ForeignKey(
                        name: "FK_PhieuChis_NhaCungCaps_IdNCC",
                        column: x => x.IdNCC,
                        principalTable: "NhaCungCaps",
                        principalColumn: "IdNCC");
                    table.ForeignKey(
                        name: "FK_PhieuChis_PhanLoais_IdPhanLoai",
                        column: x => x.IdPhanLoai,
                        principalTable: "PhanLoais",
                        principalColumn: "IdPhanLoai");
                });

            migrationBuilder.CreateTable(
                name: "PhieuThus",
                columns: table => new
                {
                    IdPhieuThu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNTM = table.Column<int>(type: "int", nullable: false),
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false),
                    IdPhanLoai = table.Column<int>(type: "int", nullable: true),
                    Ngay = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuThus", x => x.IdPhieuThu);
                    table.ForeignKey(
                        name: "FK_PhieuThus_ChuyenDis_IdChuyenDi",
                        column: x => x.IdChuyenDi,
                        principalTable: "ChuyenDis",
                        principalColumn: "IdChuyenDi",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhieuThus_NhaThuMuas_IdNTM",
                        column: x => x.IdNTM,
                        principalTable: "NhaThuMuas",
                        principalColumn: "IdNTM",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhieuThus_PhanLoais_IdPhanLoai",
                        column: x => x.IdPhanLoai,
                        principalTable: "PhanLoais",
                        principalColumn: "IdPhanLoai");
                });

            migrationBuilder.CreateTable(
                name: "ChiTietPhieuChis",
                columns: table => new
                {
                    IdChiTietPhieuChi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPhieuChi = table.Column<int>(type: "int", nullable: false),
                    TenSp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietPhieuChis", x => x.IdChiTietPhieuChi);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuChis_PhieuChis_IdPhieuChi",
                        column: x => x.IdPhieuChi,
                        principalTable: "PhieuChis",
                        principalColumn: "IdPhieuChi",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChitietPhieuThus",
                columns: table => new
                {
                    IdChiTietPhieuThu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPhieuThu = table.Column<int>(type: "int", nullable: false),
                    IdThuysan = table.Column<int>(type: "int", nullable: false),
                    SLuong = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChitietPhieuThus", x => x.IdChiTietPhieuThu);
                    table.ForeignKey(
                        name: "FK_ChitietPhieuThus_PhieuThus_IdPhieuThu",
                        column: x => x.IdPhieuThu,
                        principalTable: "PhieuThus",
                        principalColumn: "IdPhieuThu",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChitietPhieuThus_Thuysans_IdThuysan",
                        column: x => x.IdThuysan,
                        principalTable: "Thuysans",
                        principalColumn: "IdThuysan",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietChuyenDis_IdChuyenDi",
                table: "ChiTietChuyenDis",
                column: "IdChuyenDi");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietChuyenDis_IdThuyenVien",
                table: "ChiTietChuyenDis",
                column: "IdThuyenVien");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi",
                table: "ChiTietPhieuChis",
                column: "IdPhieuChi");

            migrationBuilder.CreateIndex(
                name: "IX_ChitietPhieuThus_IdPhieuThu",
                table: "ChitietPhieuThus",
                column: "IdPhieuThu");

            migrationBuilder.CreateIndex(
                name: "IX_ChitietPhieuThus_IdThuysan",
                table: "ChitietPhieuThus",
                column: "IdThuysan");

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenDis_IdGiayPhep",
                table: "ChuyenDis",
                column: "IdGiayPhep");

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenDis_IdTau",
                table: "ChuyenDis",
                column: "IdTau");

            migrationBuilder.CreateIndex(
                name: "IX_GiayPheps_IdTau",
                table: "GiayPheps",
                column: "IdTau");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungs_IdVaiTro",
                table: "NguoiDungs",
                column: "IdVaiTro");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuChis_IdChuyenDi",
                table: "PhieuChis",
                column: "IdChuyenDi");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuChis_IdNCC",
                table: "PhieuChis",
                column: "IdNCC");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuChis_IdPhanLoai",
                table: "PhieuChis",
                column: "IdPhanLoai");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuThus_IdChuyenDi",
                table: "PhieuThus",
                column: "IdChuyenDi");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuThus_IdNTM",
                table: "PhieuThus",
                column: "IdNTM");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuThus_IdPhanLoai",
                table: "PhieuThus",
                column: "IdPhanLoai");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_IdChucVu",
                table: "ThuyenViens",
                column: "IdChucVu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietChuyenDis");

            migrationBuilder.DropTable(
                name: "ChiTietPhieuChis");

            migrationBuilder.DropTable(
                name: "ChitietPhieuThus");

            migrationBuilder.DropTable(
                name: "NguoiDungs");

            migrationBuilder.DropTable(
                name: "ThuyenViens");

            migrationBuilder.DropTable(
                name: "PhieuChis");

            migrationBuilder.DropTable(
                name: "PhieuThus");

            migrationBuilder.DropTable(
                name: "Thuysans");

            migrationBuilder.DropTable(
                name: "VaiTros");

            migrationBuilder.DropTable(
                name: "ChucVus");

            migrationBuilder.DropTable(
                name: "NhaCungCaps");

            migrationBuilder.DropTable(
                name: "ChuyenDis");

            migrationBuilder.DropTable(
                name: "NhaThuMuas");

            migrationBuilder.DropTable(
                name: "PhanLoais");

            migrationBuilder.DropTable(
                name: "GiayPheps");

            migrationBuilder.DropTable(
                name: "ConTaus");
        }
    }
}
