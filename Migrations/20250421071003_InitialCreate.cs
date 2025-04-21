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
                    TenChucVu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChucVus", x => x.IdChucVu);
                });

            migrationBuilder.CreateTable(
                name: "NguoiDungs",
                columns: table => new
                {
                    IdNguoiDung = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NgayThangNamSinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NguoiDungs", x => x.IdNguoiDung);
                });

            migrationBuilder.CreateTable(
                name: "NhaCungCaps",
                columns: table => new
                {
                    IdNCC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNCC = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                    TenNTM = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SDT = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaThuMuas", x => x.IdNTM);
                });

            migrationBuilder.CreateTable(
                name: "SanPhams",
                columns: table => new
                {
                    IdSanPham = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenSanPham = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPhams", x => x.IdSanPham);
                });

            migrationBuilder.CreateTable(
                name: "Thuysans",
                columns: table => new
                {
                    IdThuysan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenThuysan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                    Mota = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTros", x => x.IdVaiTro);
                });

            migrationBuilder.CreateTable(
                name: "ConTaus",
                columns: table => new
                {
                    IdTau = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSoTau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdNguoiQuanLy = table.Column<int>(type: "int", nullable: false),
                    TenChuTau = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CongSuatMay = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ChieuDai = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NgayDangKiem = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Trangthai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConTaus", x => x.IdTau);
                    table.ForeignKey(
                        name: "FK_ConTaus_NguoiDungs_IdNguoiQuanLy",
                        column: x => x.IdNguoiQuanLy,
                        principalTable: "NguoiDungs",
                        principalColumn: "IdNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThuyenViens",
                columns: table => new
                {
                    IdThuyenVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenThuyenVien = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IdChucVu = table.Column<int>(type: "int", nullable: false),
                    CCCD = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HinhAnh = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IdNguoiQuanLy = table.Column<int>(type: "int", nullable: false),
                    IdTaiKhoanNguoiDung = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThuyenViens", x => x.IdThuyenVien);
                    table.ForeignKey(
                        name: "FK_ThuyenViens_ChucVus_IdChucVu",
                        column: x => x.IdChucVu,
                        principalTable: "ChucVus",
                        principalColumn: "IdChucVu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThuyenViens_NguoiDungs_IdNguoiQuanLy",
                        column: x => x.IdNguoiQuanLy,
                        principalTable: "NguoiDungs",
                        principalColumn: "IdNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThuyenViens_NguoiDungs_IdTaiKhoanNguoiDung",
                        column: x => x.IdTaiKhoanNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "IdNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VaiTroNguoiDungs",
                columns: table => new
                {
                    IdNguoiDung = table.Column<int>(type: "int", nullable: false),
                    IdVaiTro = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTroNguoiDungs", x => new { x.IdNguoiDung, x.IdVaiTro });
                    table.ForeignKey(
                        name: "FK_VaiTroNguoiDungs_NguoiDungs_IdNguoiDung",
                        column: x => x.IdNguoiDung,
                        principalTable: "NguoiDungs",
                        principalColumn: "IdNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VaiTroNguoiDungs_VaiTros_IdVaiTro",
                        column: x => x.IdVaiTro,
                        principalTable: "VaiTros",
                        principalColumn: "IdVaiTro",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChuyenDis",
                columns: table => new
                {
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayDi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayVe = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdTau = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuyenDis", x => x.IdChuyenDi);
                    table.ForeignKey(
                        name: "FK_ChuyenDis_ConTaus_IdTau",
                        column: x => x.IdTau,
                        principalTable: "ConTaus",
                        principalColumn: "IdTau",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GiayPheps",
                columns: table => new
                {
                    IdGiayPhep = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenGiayPhep = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdTau = table.Column<int>(type: "int", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HinhAnh = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiayPheps", x => x.IdGiayPhep);
                    table.ForeignKey(
                        name: "FK_GiayPheps_ConTaus_IdTau",
                        column: x => x.IdTau,
                        principalTable: "ConTaus",
                        principalColumn: "IdTau",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhanQuyenThuyenViens",
                columns: table => new
                {
                    IdPhanQuyen = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdChuTau = table.Column<int>(type: "int", nullable: false),
                    IdThuyenVien = table.Column<int>(type: "int", nullable: false),
                    LoaiDuLieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QuyenXem = table.Column<bool>(type: "bit", nullable: false),
                    QuyenThem = table.Column<bool>(type: "bit", nullable: false),
                    QuyenSua = table.Column<bool>(type: "bit", nullable: false),
                    QuyenPheDuyet = table.Column<bool>(type: "bit", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanQuyenThuyenViens", x => x.IdPhanQuyen);
                    table.ForeignKey(
                        name: "FK_PhanQuyenThuyenViens_NguoiDungs_IdChuTau",
                        column: x => x.IdChuTau,
                        principalTable: "NguoiDungs",
                        principalColumn: "IdNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhanQuyenThuyenViens_ThuyenViens_IdThuyenVien",
                        column: x => x.IdThuyenVien,
                        principalTable: "ThuyenViens",
                        principalColumn: "IdThuyenVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietChuyenDis",
                columns: table => new
                {
                    IdChiTietChuyenDi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false),
                    IdThuyenvien = table.Column<int>(type: "int", nullable: false),
                    ViTri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietChuyenDis", x => x.IdChiTietChuyenDi);
                    table.ForeignKey(
                        name: "FK_ChiTietChuyenDis_ChuyenDis_IdChuyenDi",
                        column: x => x.IdChuyenDi,
                        principalTable: "ChuyenDis",
                        principalColumn: "IdChuyenDi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietChuyenDis_ThuyenViens_IdThuyenvien",
                        column: x => x.IdThuyenvien,
                        principalTable: "ThuyenViens",
                        principalColumn: "IdThuyenVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhieuChis",
                columns: table => new
                {
                    IdPhieuChi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNCC = table.Column<int>(type: "int", nullable: true),
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ngay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuChis", x => x.IdPhieuChi);
                    table.ForeignKey(
                        name: "FK_PhieuChis_ChuyenDis_IdChuyenDi",
                        column: x => x.IdChuyenDi,
                        principalTable: "ChuyenDis",
                        principalColumn: "IdChuyenDi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuChis_NhaCungCaps_IdNCC",
                        column: x => x.IdNCC,
                        principalTable: "NhaCungCaps",
                        principalColumn: "IdNCC",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhieuThus",
                columns: table => new
                {
                    IdPhieuThu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNTM = table.Column<int>(type: "int", nullable: true),
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ngay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuThus", x => x.IdPhieuThu);
                    table.ForeignKey(
                        name: "FK_PhieuThus_ChuyenDis_IdChuyenDi",
                        column: x => x.IdChuyenDi,
                        principalTable: "ChuyenDis",
                        principalColumn: "IdChuyenDi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuThus_NhaThuMuas_IdNTM",
                        column: x => x.IdNTM,
                        principalTable: "NhaThuMuas",
                        principalColumn: "IdNTM",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietPhieuChis",
                columns: table => new
                {
                    IdChiTietPhieuChi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPhieuChi = table.Column<int>(type: "int", nullable: false),
                    IdSanPham = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietPhieuChis", x => x.IdChiTietPhieuChi);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuChis_PhieuChis_IdPhieuChi",
                        column: x => x.IdPhieuChi,
                        principalTable: "PhieuChis",
                        principalColumn: "IdPhieuChi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuChis_SanPhams_IdSanPham",
                        column: x => x.IdSanPham,
                        principalTable: "SanPhams",
                        principalColumn: "IdSanPham",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietPhieuThu",
                columns: table => new
                {
                    IdChiTietPhieuThu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPhieuThu = table.Column<int>(type: "int", nullable: false),
                    IdThuysan = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietPhieuThu", x => x.IdChiTietPhieuThu);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuThu_PhieuThus_IdPhieuThu",
                        column: x => x.IdPhieuThu,
                        principalTable: "PhieuThus",
                        principalColumn: "IdPhieuThu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietPhieuThu_Thuysans_IdThuysan",
                        column: x => x.IdThuysan,
                        principalTable: "Thuysans",
                        principalColumn: "IdThuysan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietChuyenDis_IdChuyenDi_IdThuyenvien",
                table: "ChiTietChuyenDis",
                columns: new[] { "IdChuyenDi", "IdThuyenvien" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietChuyenDis_IdThuyenvien",
                table: "ChiTietChuyenDis",
                column: "IdThuyenvien");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi",
                table: "ChiTietPhieuChis",
                column: "IdPhieuChi");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuChis_IdSanPham",
                table: "ChiTietPhieuChis",
                column: "IdSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuThu_IdPhieuThu",
                table: "ChiTietPhieuThu",
                column: "IdPhieuThu");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuThu_IdThuysan",
                table: "ChiTietPhieuThu",
                column: "IdThuysan");

            migrationBuilder.CreateIndex(
                name: "IX_ChucVus_TenChucVu",
                table: "ChucVus",
                column: "TenChucVu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenDis_IdTau",
                table: "ChuyenDis",
                column: "IdTau");

            migrationBuilder.CreateIndex(
                name: "IX_ConTaus_IdNguoiQuanLy",
                table: "ConTaus",
                column: "IdNguoiQuanLy");

            migrationBuilder.CreateIndex(
                name: "IX_ConTaus_MaSoTau",
                table: "ConTaus",
                column: "MaSoTau",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GiayPheps_IdTau",
                table: "GiayPheps",
                column: "IdTau");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungs_Email",
                table: "NguoiDungs",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NguoiDungs_TaiKhoan",
                table: "NguoiDungs",
                column: "TaiKhoan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NhaCungCaps_TenNCC",
                table: "NhaCungCaps",
                column: "TenNCC",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NhaThuMuas_TenNTM",
                table: "NhaThuMuas",
                column: "TenNTM",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhanQuyenThuyenViens_IdChuTau_IdThuyenVien_LoaiDuLieu",
                table: "PhanQuyenThuyenViens",
                columns: new[] { "IdChuTau", "IdThuyenVien", "LoaiDuLieu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhanQuyenThuyenViens_IdThuyenVien",
                table: "PhanQuyenThuyenViens",
                column: "IdThuyenVien");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuChis_IdChuyenDi",
                table: "PhieuChis",
                column: "IdChuyenDi");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuChis_IdNCC",
                table: "PhieuChis",
                column: "IdNCC");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuThus_IdChuyenDi",
                table: "PhieuThus",
                column: "IdChuyenDi");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuThus_IdNTM",
                table: "PhieuThus",
                column: "IdNTM");

            migrationBuilder.CreateIndex(
                name: "IX_SanPhams_TenSanPham",
                table: "SanPhams",
                column: "TenSanPham",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_CCCD",
                table: "ThuyenViens",
                column: "CCCD",
                unique: true,
                filter: "[CCCD] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_IdChucVu",
                table: "ThuyenViens",
                column: "IdChucVu");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_IdNguoiQuanLy",
                table: "ThuyenViens",
                column: "IdNguoiQuanLy");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_IdTaiKhoanNguoiDung",
                table: "ThuyenViens",
                column: "IdTaiKhoanNguoiDung",
                unique: true,
                filter: "[IdTaiKhoanNguoiDung] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Thuysans_TenThuysan",
                table: "Thuysans",
                column: "TenThuysan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VaiTroNguoiDungs_IdVaiTro",
                table: "VaiTroNguoiDungs",
                column: "IdVaiTro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietChuyenDis");

            migrationBuilder.DropTable(
                name: "ChiTietPhieuChis");

            migrationBuilder.DropTable(
                name: "ChiTietPhieuThu");

            migrationBuilder.DropTable(
                name: "GiayPheps");

            migrationBuilder.DropTable(
                name: "PhanQuyenThuyenViens");

            migrationBuilder.DropTable(
                name: "VaiTroNguoiDungs");

            migrationBuilder.DropTable(
                name: "PhieuChis");

            migrationBuilder.DropTable(
                name: "SanPhams");

            migrationBuilder.DropTable(
                name: "PhieuThus");

            migrationBuilder.DropTable(
                name: "Thuysans");

            migrationBuilder.DropTable(
                name: "ThuyenViens");

            migrationBuilder.DropTable(
                name: "VaiTros");

            migrationBuilder.DropTable(
                name: "NhaCungCaps");

            migrationBuilder.DropTable(
                name: "ChuyenDis");

            migrationBuilder.DropTable(
                name: "NhaThuMuas");

            migrationBuilder.DropTable(
                name: "ChucVus");

            migrationBuilder.DropTable(
                name: "ConTaus");

            migrationBuilder.DropTable(
                name: "NguoiDungs");
        }
    }
}
