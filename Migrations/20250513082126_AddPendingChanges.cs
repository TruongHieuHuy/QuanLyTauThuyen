using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    /// <inheritdoc />
    public partial class AddPendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietChuyenDis_ThuyenViens_IdThuyenvien",
                table: "ChiTietChuyenDis");

            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietPhieuThu_Thuysans_IdThuysan",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiQuanLy",
                table: "ConTaus");

            migrationBuilder.DropForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdNguoiQuanLy",
                table: "ThuyenViens");

            migrationBuilder.DropForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdTaiKhoanNguoiDung",
                table: "ThuyenViens");

            migrationBuilder.DropForeignKey(
                name: "FK_VaiTroNguoiDungs_NguoiDungs_IdNguoiDung",
                table: "VaiTroNguoiDungs");

            migrationBuilder.DropForeignKey(
                name: "FK_VaiTroNguoiDungs_VaiTros_IdVaiTro",
                table: "VaiTroNguoiDungs");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_IdNguoiQuanLy",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_IdTaiKhoanNguoiDung",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_GiayPheps_IdTau",
                table: "GiayPheps");

            migrationBuilder.DropIndex(
                name: "IX_ConTaus_MaSoTau",
                table: "ConTaus");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietPhieuThu_IdPhieuThu",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Thuysans");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "Thuysans");

            migrationBuilder.DropColumn(
                name: "Mota",
                table: "Thuysans");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "HinhAnh",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "IdNguoiQuanLy",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SanPhams");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "SanPhams");

            migrationBuilder.DropColumn(
                name: "Mota",
                table: "SanPhams");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "PhieuThus");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "PhieuThus");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "PhieuChis");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "PhieuChis");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "SDT",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "SDT",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "NgayThangNamSinh",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "MoTa",
                table: "GiayPheps");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "TenChuTau",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "Trangthai",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "NgayDi",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "Mota",
                table: "ChucVus");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropColumn(
                name: "DonGia",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "DonGia",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ChiTietChuyenDis");

            migrationBuilder.DropColumn(
                name: "LastModifiedAt",
                table: "ChiTietChuyenDis");

            migrationBuilder.RenameColumn(
                name: "Mota",
                table: "VaiTros",
                newName: "MoTa");

            migrationBuilder.RenameColumn(
                name: "TenThuysan",
                table: "Thuysans",
                newName: "TenThuySan");

            migrationBuilder.RenameColumn(
                name: "IdThuysan",
                table: "Thuysans",
                newName: "IdThuySan");

            migrationBuilder.RenameIndex(
                name: "IX_Thuysans_TenThuysan",
                table: "Thuysans",
                newName: "IX_Thuysans_TenThuySan");

            migrationBuilder.RenameColumn(
                name: "TenThuyenVien",
                table: "ThuyenViens",
                newName: "HoTenThuyenVien");

            migrationBuilder.RenameColumn(
                name: "IdTaiKhoanNguoiDung",
                table: "ThuyenViens",
                newName: "NguoiDungIdNguoiDung1");

            migrationBuilder.RenameColumn(
                name: "TrangThai",
                table: "PhieuThus",
                newName: "TrangThaiPhieuThu");

            migrationBuilder.RenameColumn(
                name: "Ngay",
                table: "PhieuThus",
                newName: "NgayLapPhieuThu");

            migrationBuilder.RenameColumn(
                name: "TrangThai",
                table: "PhieuChis",
                newName: "TrangThaiPhieuChi");

            migrationBuilder.RenameColumn(
                name: "Ngay",
                table: "PhieuChis",
                newName: "NgayLapPhieuChi");

            migrationBuilder.RenameColumn(
                name: "LastModifiedAt",
                table: "NguoiDungs",
                newName: "NgayTao");

            migrationBuilder.RenameColumn(
                name: "MaSoTau",
                table: "ConTaus",
                newName: "TrangThaiTau");

            migrationBuilder.RenameColumn(
                name: "IdNguoiQuanLy",
                table: "ConTaus",
                newName: "IdNguoiDung_ChuTau");

            migrationBuilder.RenameIndex(
                name: "IX_ConTaus_IdNguoiQuanLy",
                table: "ConTaus",
                newName: "IX_ConTaus_IdNguoiDung_ChuTau");

            migrationBuilder.RenameColumn(
                name: "TrangThai",
                table: "ChuyenDis",
                newName: "TrangThaiChuyenDi");

            migrationBuilder.RenameColumn(
                name: "NgayVe",
                table: "ChuyenDis",
                newName: "NgayXuatBen");

            migrationBuilder.RenameColumn(
                name: "IdThuysan",
                table: "ChiTietPhieuThu",
                newName: "IdThuySan");

            migrationBuilder.RenameColumn(
                name: "SoLuong",
                table: "ChiTietPhieuThu",
                newName: "DonGiaBan");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietPhieuThu_IdThuysan",
                table: "ChiTietPhieuThu",
                newName: "IX_ChiTietPhieuThu_IdThuySan");

            migrationBuilder.RenameColumn(
                name: "SoLuong",
                table: "ChiTietPhieuChis",
                newName: "DonGiaMua");

            migrationBuilder.RenameColumn(
                name: "IdThuyenvien",
                table: "ChiTietChuyenDis",
                newName: "IdThuyenVien");

            migrationBuilder.RenameColumn(
                name: "ViTri",
                table: "ChiTietChuyenDis",
                newName: "VaiTroTrongChuyen");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietChuyenDis_IdThuyenvien",
                table: "ChiTietChuyenDis",
                newName: "IX_ChiTietChuyenDis_IdThuyenVien");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietChuyenDis_IdChuyenDi_IdThuyenvien",
                table: "ChiTietChuyenDis",
                newName: "IX_ChiTietChuyenDis_IdChuyenDi_IdThuyenVien");

            migrationBuilder.AlterColumn<string>(
                name: "TenVaiTro",
                table: "VaiTros",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "MoTa",
                table: "VaiTros",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdVaiTro",
                table: "VaiTroNguoiDungs",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "IdNguoiDung",
                table: "VaiTroNguoiDungs",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayGan",
                table: "VaiTroNguoiDungs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "TenThuySan",
                table: "Thuysans",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "MoTaThuySan",
                table: "Thuysans",
                type: "ntext",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SDT",
                table: "ThuyenViens",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(11)",
                oldMaxLength: 11,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "ThuyenViens",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuThuyenVien",
                table: "ThuyenViens",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HinhAnhThuyenVien",
                table: "ThuyenViens",
                type: "varchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdNguoiDung_ThuyenVien",
                table: "ThuyenViens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgaySinh",
                table: "ThuyenViens",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungIdNguoiDung",
                table: "ThuyenViens",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenSanPham",
                table: "SanPhams",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "DonViTinhSP",
                table: "SanPhams",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LoaiSanPham",
                table: "SanPhams",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoTaSanPham",
                table: "SanPhams",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuPhieuThu",
                table: "PhieuThus",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HinhThucThanhToanThu",
                table: "PhieuThus",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoHoaDonThu",
                table: "PhieuThus",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TongTienThu",
                table: "PhieuThus",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "IdChuyenDi",
                table: "PhieuChis",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "GhiChuPhieuChi",
                table: "PhieuChis",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HinhThucThanhToanChi",
                table: "PhieuChis",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoChi",
                table: "PhieuChis",
                type: "nvarchar(255)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SoHoaDonChi",
                table: "PhieuChis",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TongTienChi",
                table: "PhieuChis",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "TenNTM",
                table: "NhaThuMuas",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<string>(
                name: "DiaChiNTM",
                table: "NhaThuMuas",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailNTM",
                table: "NhaThuMuas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuNTM",
                table: "NhaThuMuas",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SDTNTM",
                table: "NhaThuMuas",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenNCC",
                table: "NhaCungCaps",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<string>(
                name: "DiaChiNCC",
                table: "NhaCungCaps",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailNCC",
                table: "NhaCungCaps",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuNCC",
                table: "NhaCungCaps",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SDTNCC",
                table: "NhaCungCaps",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MatKhau",
                table: "NguoiDungs",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "NguoiDungs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TrangThai",
                table: "NguoiDungs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "TenGiayPhep",
                table: "GiayPheps",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayHetHan",
                table: "GiayPheps",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayCap",
                table: "GiayPheps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HinhAnh",
                table: "GiayPheps",
                type: "varchar(max)",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoTaGiayPhep",
                table: "GiayPheps",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiCap",
                table: "GiayPheps",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoGiayPhep",
                table: "GiayPheps",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "ChieuDai",
                table: "ConTaus",
                type: "decimal(5,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuTau",
                table: "ConTaus",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HinhAnhTau",
                table: "ConTaus",
                type: "varchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NamDong",
                table: "ConTaus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayHetHanDangKiem",
                table: "ConTaus",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nghe",
                table: "ConTaus",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguoiDungIdNguoiDung",
                table: "ConTaus",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoDangKy",
                table: "ConTaus",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VungHoatDong",
                table: "ConTaus",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CangCapBen",
                table: "ChuyenDis",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CangXuatBen",
                table: "ChuyenDis",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuChuyenDi",
                table: "ChuyenDis",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdThuyenTruong",
                table: "ChuyenDis",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayCapBen",
                table: "ChuyenDis",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoChuyenDiTrongNam",
                table: "ChuyenDis",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenChucVu",
                table: "ChucVus",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "MoTaChucVu",
                table: "ChucVus",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuChiTietThu",
                table: "ChiTietPhieuThu",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SoLuongBan",
                table: "ChiTietPhieuThu",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ThanhTienThu",
                table: "ChiTietPhieuThu",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdSanPham",
                table: "ChiTietPhieuChis",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "GhiChuChiTietChi",
                table: "ChiTietPhieuChis",
                type: "ntext",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SoLuongMua",
                table: "ChiTietPhieuChis",
                type: "decimal(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenHangMucChi",
                table: "ChiTietPhieuChis",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ThanhTienChi",
                table: "ChiTietPhieuChis",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChungChis",
                columns: table => new
                {
                    IdChungChiTV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdThuyenVien = table.Column<int>(type: "int", nullable: false),
                    TenChungChi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SoChungChi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NoiCapChungChi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayCapChungChi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHetHanChungChi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HinhAnhScanChungChi = table.Column<string>(type: "varchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChungChis", x => x.IdChungChiTV);
                    table.ForeignKey(
                        name: "FK_ChungChis_ThuyenViens_IdThuyenVien",
                        column: x => x.IdThuyenVien,
                        principalTable: "ThuyenViens",
                        principalColumn: "IdThuyenVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NhatKyKhaiThac",
                columns: table => new
                {
                    IdNhatKyKhaiThac = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdChuyenDi = table.Column<int>(type: "int", nullable: false),
                    MaSoTauGhiNhan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ThoiGianBatDauKT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThucKT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KinhDo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ViDo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MoTaViTriKhaiThac = table.Column<string>(type: "ntext", nullable: true),
                    NguCu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SoLuongNguCuSuDung = table.Column<int>(type: "int", nullable: true),
                    DoSauNguCu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DoDaiNguCu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GhiChu = table.Column<string>(type: "ntext", nullable: true),
                    IdNguoiGhiNhatKy = table.Column<int>(type: "int", nullable: true),
                    DieuKienThoiTiet = table.Column<string>(type: "ntext", nullable: true),
                    NgayGioGhiNhatKy = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatKyKhaiThac", x => x.IdNhatKyKhaiThac);
                    table.ForeignKey(
                        name: "FK_NhatKyKhaiThac_ChuyenDis_IdChuyenDi",
                        column: x => x.IdChuyenDi,
                        principalTable: "ChuyenDis",
                        principalColumn: "IdChuyenDi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NhatKyKhaiThac_NguoiDungs_IdNguoiGhiNhatKy",
                        column: x => x.IdNguoiGhiNhatKy,
                        principalTable: "NguoiDungs",
                        principalColumn: "IdNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietNhatKyKhaiThacs",
                columns: table => new
                {
                    IdChiTietNhatKyKT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdNhatKyKhaiThac = table.Column<int>(type: "int", nullable: false),
                    IdThuySan = table.Column<int>(type: "int", nullable: false),
                    SoLuongUocTinh = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GhiChuChiTietSanLuong = table.Column<string>(type: "ntext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietNhatKyKhaiThacs", x => x.IdChiTietNhatKyKT);
                    table.ForeignKey(
                        name: "FK_ChiTietNhatKyKhaiThacs_NhatKyKhaiThac_IdNhatKyKhaiThac",
                        column: x => x.IdNhatKyKhaiThac,
                        principalTable: "NhatKyKhaiThac",
                        principalColumn: "IdNhatKyKhaiThac",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietNhatKyKhaiThacs_Thuysans_IdThuySan",
                        column: x => x.IdThuySan,
                        principalTable: "Thuysans",
                        principalColumn: "IdThuySan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VaiTros_TenVaiTro",
                table: "VaiTros",
                column: "TenVaiTro",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens",
                column: "IdNguoiDung_ThuyenVien",
                unique: true,
                filter: "[IdNguoiDung_ThuyenVien] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung",
                table: "ThuyenViens",
                column: "NguoiDungIdNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung1",
                table: "ThuyenViens",
                column: "NguoiDungIdNguoiDung1");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuThus_SoHoaDonThu",
                table: "PhieuThus",
                column: "SoHoaDonThu",
                unique: true,
                filter: "[SoHoaDonThu] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuChis_SoHoaDonChi",
                table: "PhieuChis",
                column: "SoHoaDonChi",
                unique: true,
                filter: "[SoHoaDonChi] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GiayPheps_IdTau_TenGiayPhep_SoGiayPhep",
                table: "GiayPheps",
                columns: new[] { "IdTau", "TenGiayPhep", "SoGiayPhep" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConTaus_NguoiDungIdNguoiDung",
                table: "ConTaus",
                column: "NguoiDungIdNguoiDung");

            migrationBuilder.CreateIndex(
                name: "IX_ConTaus_SoDangKy",
                table: "ConTaus",
                column: "SoDangKy",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenDis_IdThuyenTruong",
                table: "ChuyenDis",
                column: "IdThuyenTruong");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuThu_IdPhieuThu_IdThuySan",
                table: "ChiTietPhieuThu",
                columns: new[] { "IdPhieuThu", "IdThuySan" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi_IdSanPham",
                table: "ChiTietPhieuChis",
                columns: new[] { "IdPhieuChi", "IdSanPham" },
                unique: true,
                filter: "[IdSanPham] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi_TenHangMucChi",
                table: "ChiTietPhieuChis",
                columns: new[] { "IdPhieuChi", "TenHangMucChi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietNhatKyKhaiThacs_IdNhatKyKhaiThac_IdThuySan",
                table: "ChiTietNhatKyKhaiThacs",
                columns: new[] { "IdNhatKyKhaiThac", "IdThuySan" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietNhatKyKhaiThacs_IdThuySan",
                table: "ChiTietNhatKyKhaiThacs",
                column: "IdThuySan");

            migrationBuilder.CreateIndex(
                name: "IX_ChungChis_IdThuyenVien_SoChungChi",
                table: "ChungChis",
                columns: new[] { "IdThuyenVien", "SoChungChi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyKhaiThac_IdChuyenDi",
                table: "NhatKyKhaiThac",
                column: "IdChuyenDi");

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyKhaiThac_IdNguoiGhiNhatKy",
                table: "NhatKyKhaiThac",
                column: "IdNguoiGhiNhatKy");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietChuyenDis_ThuyenViens_IdThuyenVien",
                table: "ChiTietChuyenDis",
                column: "IdThuyenVien",
                principalTable: "ThuyenViens",
                principalColumn: "IdThuyenVien",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietPhieuThu_Thuysans_IdThuySan",
                table: "ChiTietPhieuThu",
                column: "IdThuySan",
                principalTable: "Thuysans",
                principalColumn: "IdThuySan",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChuyenDis_ThuyenViens_IdThuyenTruong",
                table: "ChuyenDis",
                column: "IdThuyenTruong",
                principalTable: "ThuyenViens",
                principalColumn: "IdThuyenVien",
                onDelete: ReferentialAction.Restrict);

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

            migrationBuilder.AddForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_NguoiDungIdNguoiDung1",
                table: "ThuyenViens",
                column: "NguoiDungIdNguoiDung1",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung");

            migrationBuilder.AddForeignKey(
                name: "FK_VaiTroNguoiDungs_NguoiDungs_IdNguoiDung",
                table: "VaiTroNguoiDungs",
                column: "IdNguoiDung",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VaiTroNguoiDungs_VaiTros_IdVaiTro",
                table: "VaiTroNguoiDungs",
                column: "IdVaiTro",
                principalTable: "VaiTros",
                principalColumn: "IdVaiTro",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietChuyenDis_ThuyenViens_IdThuyenVien",
                table: "ChiTietChuyenDis");

            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietPhieuThu_Thuysans_IdThuySan",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropForeignKey(
                name: "FK_ChuyenDis_ThuyenViens_IdThuyenTruong",
                table: "ChuyenDis");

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

            migrationBuilder.DropForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_NguoiDungIdNguoiDung1",
                table: "ThuyenViens");

            migrationBuilder.DropForeignKey(
                name: "FK_VaiTroNguoiDungs_NguoiDungs_IdNguoiDung",
                table: "VaiTroNguoiDungs");

            migrationBuilder.DropForeignKey(
                name: "FK_VaiTroNguoiDungs_VaiTros_IdVaiTro",
                table: "VaiTroNguoiDungs");

            migrationBuilder.DropTable(
                name: "ChiTietNhatKyKhaiThacs");

            migrationBuilder.DropTable(
                name: "ChungChis");

            migrationBuilder.DropTable(
                name: "NhatKyKhaiThac");

            migrationBuilder.DropIndex(
                name: "IX_VaiTros_TenVaiTro",
                table: "VaiTros");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_IdNguoiDung_ThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_ThuyenViens_NguoiDungIdNguoiDung1",
                table: "ThuyenViens");

            migrationBuilder.DropIndex(
                name: "IX_PhieuThus_SoHoaDonThu",
                table: "PhieuThus");

            migrationBuilder.DropIndex(
                name: "IX_PhieuChis_SoHoaDonChi",
                table: "PhieuChis");

            migrationBuilder.DropIndex(
                name: "IX_GiayPheps_IdTau_TenGiayPhep_SoGiayPhep",
                table: "GiayPheps");

            migrationBuilder.DropIndex(
                name: "IX_ConTaus_NguoiDungIdNguoiDung",
                table: "ConTaus");

            migrationBuilder.DropIndex(
                name: "IX_ConTaus_SoDangKy",
                table: "ConTaus");

            migrationBuilder.DropIndex(
                name: "IX_ChuyenDis_IdThuyenTruong",
                table: "ChuyenDis");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietPhieuThu_IdPhieuThu_IdThuySan",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi_IdSanPham",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi_TenHangMucChi",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "NgayGan",
                table: "VaiTroNguoiDungs");

            migrationBuilder.DropColumn(
                name: "MoTaThuySan",
                table: "Thuysans");

            migrationBuilder.DropColumn(
                name: "GhiChuThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "HinhAnhThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "IdNguoiDung_ThuyenVien",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "NgaySinh",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "NguoiDungIdNguoiDung",
                table: "ThuyenViens");

            migrationBuilder.DropColumn(
                name: "DonViTinhSP",
                table: "SanPhams");

            migrationBuilder.DropColumn(
                name: "LoaiSanPham",
                table: "SanPhams");

            migrationBuilder.DropColumn(
                name: "MoTaSanPham",
                table: "SanPhams");

            migrationBuilder.DropColumn(
                name: "GhiChuPhieuThu",
                table: "PhieuThus");

            migrationBuilder.DropColumn(
                name: "HinhThucThanhToanThu",
                table: "PhieuThus");

            migrationBuilder.DropColumn(
                name: "SoHoaDonThu",
                table: "PhieuThus");

            migrationBuilder.DropColumn(
                name: "TongTienThu",
                table: "PhieuThus");

            migrationBuilder.DropColumn(
                name: "GhiChuPhieuChi",
                table: "PhieuChis");

            migrationBuilder.DropColumn(
                name: "HinhThucThanhToanChi",
                table: "PhieuChis");

            migrationBuilder.DropColumn(
                name: "LyDoChi",
                table: "PhieuChis");

            migrationBuilder.DropColumn(
                name: "SoHoaDonChi",
                table: "PhieuChis");

            migrationBuilder.DropColumn(
                name: "TongTienChi",
                table: "PhieuChis");

            migrationBuilder.DropColumn(
                name: "DiaChiNTM",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "EmailNTM",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "GhiChuNTM",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "SDTNTM",
                table: "NhaThuMuas");

            migrationBuilder.DropColumn(
                name: "DiaChiNCC",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "EmailNCC",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "GhiChuNCC",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "SDTNCC",
                table: "NhaCungCaps");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "MoTaGiayPhep",
                table: "GiayPheps");

            migrationBuilder.DropColumn(
                name: "NoiCap",
                table: "GiayPheps");

            migrationBuilder.DropColumn(
                name: "SoGiayPhep",
                table: "GiayPheps");

            migrationBuilder.DropColumn(
                name: "GhiChuTau",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "HinhAnhTau",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "NamDong",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "NgayHetHanDangKiem",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "Nghe",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "NguoiDungIdNguoiDung",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "SoDangKy",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "VungHoatDong",
                table: "ConTaus");

            migrationBuilder.DropColumn(
                name: "CangCapBen",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "CangXuatBen",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "GhiChuChuyenDi",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "IdThuyenTruong",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "NgayCapBen",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "SoChuyenDiTrongNam",
                table: "ChuyenDis");

            migrationBuilder.DropColumn(
                name: "MoTaChucVu",
                table: "ChucVus");

            migrationBuilder.DropColumn(
                name: "GhiChuChiTietThu",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropColumn(
                name: "SoLuongBan",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropColumn(
                name: "ThanhTienThu",
                table: "ChiTietPhieuThu");

            migrationBuilder.DropColumn(
                name: "GhiChuChiTietChi",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "SoLuongMua",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "TenHangMucChi",
                table: "ChiTietPhieuChis");

            migrationBuilder.DropColumn(
                name: "ThanhTienChi",
                table: "ChiTietPhieuChis");

            migrationBuilder.RenameColumn(
                name: "MoTa",
                table: "VaiTros",
                newName: "Mota");

            migrationBuilder.RenameColumn(
                name: "TenThuySan",
                table: "Thuysans",
                newName: "TenThuysan");

            migrationBuilder.RenameColumn(
                name: "IdThuySan",
                table: "Thuysans",
                newName: "IdThuysan");

            migrationBuilder.RenameIndex(
                name: "IX_Thuysans_TenThuySan",
                table: "Thuysans",
                newName: "IX_Thuysans_TenThuysan");

            migrationBuilder.RenameColumn(
                name: "NguoiDungIdNguoiDung1",
                table: "ThuyenViens",
                newName: "IdTaiKhoanNguoiDung");

            migrationBuilder.RenameColumn(
                name: "HoTenThuyenVien",
                table: "ThuyenViens",
                newName: "TenThuyenVien");

            migrationBuilder.RenameColumn(
                name: "TrangThaiPhieuThu",
                table: "PhieuThus",
                newName: "TrangThai");

            migrationBuilder.RenameColumn(
                name: "NgayLapPhieuThu",
                table: "PhieuThus",
                newName: "Ngay");

            migrationBuilder.RenameColumn(
                name: "TrangThaiPhieuChi",
                table: "PhieuChis",
                newName: "TrangThai");

            migrationBuilder.RenameColumn(
                name: "NgayLapPhieuChi",
                table: "PhieuChis",
                newName: "Ngay");

            migrationBuilder.RenameColumn(
                name: "NgayTao",
                table: "NguoiDungs",
                newName: "LastModifiedAt");

            migrationBuilder.RenameColumn(
                name: "TrangThaiTau",
                table: "ConTaus",
                newName: "MaSoTau");

            migrationBuilder.RenameColumn(
                name: "IdNguoiDung_ChuTau",
                table: "ConTaus",
                newName: "IdNguoiQuanLy");

            migrationBuilder.RenameIndex(
                name: "IX_ConTaus_IdNguoiDung_ChuTau",
                table: "ConTaus",
                newName: "IX_ConTaus_IdNguoiQuanLy");

            migrationBuilder.RenameColumn(
                name: "TrangThaiChuyenDi",
                table: "ChuyenDis",
                newName: "TrangThai");

            migrationBuilder.RenameColumn(
                name: "NgayXuatBen",
                table: "ChuyenDis",
                newName: "NgayVe");

            migrationBuilder.RenameColumn(
                name: "IdThuySan",
                table: "ChiTietPhieuThu",
                newName: "IdThuysan");

            migrationBuilder.RenameColumn(
                name: "DonGiaBan",
                table: "ChiTietPhieuThu",
                newName: "SoLuong");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietPhieuThu_IdThuySan",
                table: "ChiTietPhieuThu",
                newName: "IX_ChiTietPhieuThu_IdThuysan");

            migrationBuilder.RenameColumn(
                name: "DonGiaMua",
                table: "ChiTietPhieuChis",
                newName: "SoLuong");

            migrationBuilder.RenameColumn(
                name: "IdThuyenVien",
                table: "ChiTietChuyenDis",
                newName: "IdThuyenvien");

            migrationBuilder.RenameColumn(
                name: "VaiTroTrongChuyen",
                table: "ChiTietChuyenDis",
                newName: "ViTri");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietChuyenDis_IdThuyenVien",
                table: "ChiTietChuyenDis",
                newName: "IX_ChiTietChuyenDis_IdThuyenvien");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietChuyenDis_IdChuyenDi_IdThuyenVien",
                table: "ChiTietChuyenDis",
                newName: "IX_ChiTietChuyenDis_IdChuyenDi_IdThuyenvien");

            migrationBuilder.AlterColumn<string>(
                name: "TenVaiTro",
                table: "VaiTros",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Mota",
                table: "VaiTros",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdVaiTro",
                table: "VaiTroNguoiDungs",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "IdNguoiDung",
                table: "VaiTroNguoiDungs",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AlterColumn<string>(
                name: "TenThuysan",
                table: "Thuysans",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Thuysans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "Thuysans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Mota",
                table: "Thuysans",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SDT",
                table: "ThuyenViens",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "ThuyenViens",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ThuyenViens",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<byte[]>(
                name: "HinhAnh",
                table: "ThuyenViens",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdNguoiQuanLy",
                table: "ThuyenViens",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "ThuyenViens",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "TenSanPham",
                table: "SanPhams",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SanPhams",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "SanPhams",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Mota",
                table: "SanPhams",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "PhieuThus",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "PhieuThus",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "IdChuyenDi",
                table: "PhieuChis",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "PhieuChis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "PhieuChis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "TenNTM",
                table: "NhaThuMuas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "NhaThuMuas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "NhaThuMuas",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "NhaThuMuas",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "NhaThuMuas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SDT",
                table: "NhaThuMuas",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenNCC",
                table: "NhaCungCaps",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "NhaCungCaps",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "NhaCungCaps",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SDT",
                table: "NhaCungCaps",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MatKhau",
                table: "NguoiDungs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "NguoiDungs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "NguoiDungs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayThangNamSinh",
                table: "NguoiDungs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenGiayPhep",
                table: "GiayPheps",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayHetHan",
                table: "GiayPheps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayCap",
                table: "GiayPheps",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<byte[]>(
                name: "HinhAnh",
                table: "GiayPheps",
                type: "varbinary(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoTa",
                table: "GiayPheps",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ChieuDai",
                table: "ConTaus",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ConTaus",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "ConTaus",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "TenChuTau",
                table: "ConTaus",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Trangthai",
                table: "ConTaus",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "ChuyenDis",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDi",
                table: "ChuyenDis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "TenChucVu",
                table: "ChucVus",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "Mota",
                table: "ChucVus",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ChiTietPhieuThu",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "DonGia",
                table: "ChiTietPhieuThu",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "ChiTietPhieuThu",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "ChiTietPhieuThu",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "IdSanPham",
                table: "ChiTietPhieuChis",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ChiTietPhieuChis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "DonGia",
                table: "ChiTietPhieuChis",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "ChiTietPhieuChis",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "ChiTietPhieuChis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ChiTietChuyenDis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "ChiTietChuyenDis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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
                name: "IX_GiayPheps_IdTau",
                table: "GiayPheps",
                column: "IdTau");

            migrationBuilder.CreateIndex(
                name: "IX_ConTaus_MaSoTau",
                table: "ConTaus",
                column: "MaSoTau",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuThu_IdPhieuThu",
                table: "ChiTietPhieuThu",
                column: "IdPhieuThu");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietPhieuChis_IdPhieuChi",
                table: "ChiTietPhieuChis",
                column: "IdPhieuChi");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietChuyenDis_ThuyenViens_IdThuyenvien",
                table: "ChiTietChuyenDis",
                column: "IdThuyenvien",
                principalTable: "ThuyenViens",
                principalColumn: "IdThuyenVien",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietPhieuThu_Thuysans_IdThuysan",
                table: "ChiTietPhieuThu",
                column: "IdThuysan",
                principalTable: "Thuysans",
                principalColumn: "IdThuysan",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConTaus_NguoiDungs_IdNguoiQuanLy",
                table: "ConTaus",
                column: "IdNguoiQuanLy",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdNguoiQuanLy",
                table: "ThuyenViens",
                column: "IdNguoiQuanLy",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ThuyenViens_NguoiDungs_IdTaiKhoanNguoiDung",
                table: "ThuyenViens",
                column: "IdTaiKhoanNguoiDung",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VaiTroNguoiDungs_NguoiDungs_IdNguoiDung",
                table: "VaiTroNguoiDungs",
                column: "IdNguoiDung",
                principalTable: "NguoiDungs",
                principalColumn: "IdNguoiDung",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VaiTroNguoiDungs_VaiTros_IdVaiTro",
                table: "VaiTroNguoiDungs",
                column: "IdVaiTro",
                principalTable: "VaiTros",
                principalColumn: "IdVaiTro",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
