using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using QuanLyTauThuyen.Data;

#nullable disable

namespace QuanLyTauThuyen.Migrations
{
    [DbContext(typeof(ContextTauCaDb))]
    [Migration("20250421071630_InitialCreat")]
    partial class InitialCreat
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.4")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChiTietChuyenDi", b =>
                {
                    b.Property<int>("IdChiTietChuyenDi")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdChiTietChuyenDi"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("IdChuyenDi")
                        .HasColumnType("int");

                    b.Property<int>("IdThuyenvien")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("ViTri")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("IdChiTietChuyenDi");

                    b.HasIndex("IdThuyenvien");

                    b.HasIndex("IdChuyenDi", "IdThuyenvien")
                        .IsUnique();

                    b.ToTable("ChiTietChuyenDis");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChiTietPhieuChi", b =>
                {
                    b.Property<int>("IdChiTietPhieuChi")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdChiTietPhieuChi"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("DonGia")
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("GhiChu")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("IdPhieuChi")
                        .HasColumnType("int");

                    b.Property<int>("IdSanPham")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("SoLuong")
                        .HasColumnType("decimal(18,2)");

                    b.HasKey("IdChiTietPhieuChi");

                    b.HasIndex("IdPhieuChi");

                    b.HasIndex("IdSanPham");

                    b.ToTable("ChiTietPhieuChis");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChiTietPhieuThu", b =>
                {
                    b.Property<int>("IdChiTietPhieuThu")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdChiTietPhieuThu"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("DonGia")
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("GhiChu")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("IdPhieuThu")
                        .HasColumnType("int");

                    b.Property<int>("IdThuysan")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("SoLuong")
                        .HasColumnType("decimal(18,2)");

                    b.HasKey("IdChiTietPhieuThu");

                    b.HasIndex("IdPhieuThu");

                    b.HasIndex("IdThuysan");

                    b.ToTable("ChiTietPhieuThu");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChucVu", b =>
                {
                    b.Property<int>("IdChucVu")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdChucVu"));

                    b.Property<string>("Mota")
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<string>("TenChucVu")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("IdChucVu");

                    b.HasIndex("TenChucVu")
                        .IsUnique();

                    b.ToTable("ChucVus");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChuyenDi", b =>
                {
                    b.Property<int>("IdChuyenDi")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdChuyenDi"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("GhiChu")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("IdTau")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("NgayDi")
                        .HasColumnType("datetime2");

                    b.Property<DateTime?>("NgayVe")
                        .HasColumnType("datetime2");

                    b.Property<string>("TrangThai")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("IdChuyenDi");

                    b.HasIndex("IdTau");

                    b.ToTable("ChuyenDis");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ConTau", b =>
                {
                    b.Property<int>("IdTau")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdTau"));

                    b.Property<decimal?>("ChieuDai")
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("CongSuatMay")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("IdNguoiQuanLy")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("MaSoTau")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTime?>("NgayDangKiem")
                        .HasColumnType("datetime2");

                    b.Property<string>("TenChuTau")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<string>("Trangthai")
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("IdTau");

                    b.HasIndex("IdNguoiQuanLy");

                    b.HasIndex("MaSoTau")
                        .IsUnique();

                    b.ToTable("ConTaus");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.GiayPhep", b =>
                {
                    b.Property<int>("IdGiayPhep")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdGiayPhep"));

                    b.Property<byte[]>("HinhAnh")
                        .HasColumnType("varbinary(max)");

                    b.Property<int>("IdTau")
                        .HasColumnType("int");

                    b.Property<string>("MoTa")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTime?>("NgayCap")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("NgayHetHan")
                        .HasColumnType("datetime2");

                    b.Property<string>("TenGiayPhep")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("IdGiayPhep");

                    b.HasIndex("IdTau");

                    b.ToTable("GiayPheps");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.NguoiDung", b =>
                {
                    b.Property<int>("IdNguoiDung")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdNguoiDung"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("HoTen")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("MatKhau")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTime?>("NgayThangNamSinh")
                        .HasColumnType("datetime2");

                    b.Property<string>("SDT")
                        .HasMaxLength(11)
                        .HasColumnType("nvarchar(11)");

                    b.Property<string>("TaiKhoan")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("IdNguoiDung");

                    b.HasIndex("Email")
                        .IsUnique()
                        .HasFilter("[Email] IS NOT NULL");

                    b.HasIndex("TaiKhoan")
                        .IsUnique();

                    b.ToTable("NguoiDungs");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.NhaCungCap", b =>
                {
                    b.Property<int>("IdNCC")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdNCC"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("DiaChi")
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<string>("GhiChu")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("SDT")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("TenNCC")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("IdNCC");

                    b.HasIndex("TenNCC")
                        .IsUnique();

                    b.ToTable("NhaCungCaps");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.NhaThuMua", b =>
                {
                    b.Property<int>("IdNTM")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdNTM"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("DiaChi")
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<string>("GhiChu")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("SDT")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("TenNTM")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("IdNTM");

                    b.HasIndex("TenNTM")
                        .IsUnique();

                    b.ToTable("NhaThuMuas");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhanQuyenThuyenVien", b =>
                {
                    b.Property<int>("IdPhanQuyen")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdPhanQuyen"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("GhiChu")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("IdChuTau")
                        .HasColumnType("int");

                    b.Property<int>("IdThuyenVien")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("LoaiDuLieu")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<bool>("QuyenPheDuyet")
                        .HasColumnType("bit");

                    b.Property<bool>("QuyenSua")
                        .HasColumnType("bit");

                    b.Property<bool>("QuyenThem")
                        .HasColumnType("bit");

                    b.Property<bool>("QuyenXem")
                        .HasColumnType("bit");

                    b.HasKey("IdPhanQuyen");

                    b.HasIndex("IdThuyenVien");

                    b.HasIndex("IdChuTau", "IdThuyenVien", "LoaiDuLieu")
                        .IsUnique();

                    b.ToTable("PhanQuyenThuyenViens");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhieuChi", b =>
                {
                    b.Property<int>("IdPhieuChi")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdPhieuChi"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("IdChuyenDi")
                        .HasColumnType("int");

                    b.Property<int?>("IdNCC")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("Ngay")
                        .HasColumnType("datetime2");

                    b.Property<string>("TrangThai")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("IdPhieuChi");

                    b.HasIndex("IdChuyenDi");

                    b.HasIndex("IdNCC");

                    b.ToTable("PhieuChis");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhieuThu", b =>
                {
                    b.Property<int>("IdPhieuThu")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdPhieuThu"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<int>("IdChuyenDi")
                        .HasColumnType("int");

                    b.Property<int?>("IdNTM")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("Ngay")
                        .HasColumnType("datetime2");

                    b.Property<string>("TrangThai")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("IdPhieuThu");

                    b.HasIndex("IdChuyenDi");

                    b.HasIndex("IdNTM");

                    b.ToTable("PhieuThus");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.SanPham", b =>
                {
                    b.Property<int>("IdSanPham")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdSanPham"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Mota")
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<string>("TenSanPham")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("IdSanPham");

                    b.HasIndex("TenSanPham")
                        .IsUnique();

                    b.ToTable("SanPhams");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ThuyenVien", b =>
                {
                    b.Property<int>("IdThuyenVien")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdThuyenVien"));

                    b.Property<string>("CCCD")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("DiaChi")
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<byte[]>("HinhAnh")
                        .HasColumnType("varbinary(max)");

                    b.Property<int>("IdChucVu")
                        .HasColumnType("int");

                    b.Property<int>("IdNguoiQuanLy")
                        .HasColumnType("int");

                    b.Property<int?>("IdTaiKhoanNguoiDung")
                        .HasColumnType("int");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("SDT")
                        .HasMaxLength(11)
                        .HasColumnType("nvarchar(11)");

                    b.Property<string>("TenThuyenVien")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("IdThuyenVien");

                    b.HasIndex("CCCD")
                        .IsUnique()
                        .HasFilter("[CCCD] IS NOT NULL");

                    b.HasIndex("IdChucVu");

                    b.HasIndex("IdNguoiQuanLy");

                    b.HasIndex("IdTaiKhoanNguoiDung")
                        .IsUnique()
                        .HasFilter("[IdTaiKhoanNguoiDung] IS NOT NULL");

                    b.ToTable("ThuyenViens");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.Thuysan", b =>
                {
                    b.Property<int>("IdThuysan")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdThuysan"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("LastModifiedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Mota")
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<string>("TenThuysan")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("IdThuysan");

                    b.HasIndex("TenThuysan")
                        .IsUnique();

                    b.ToTable("Thuysans");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.VaiTro", b =>
                {
                    b.Property<int>("IdVaiTro")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdVaiTro"));

                    b.Property<string>("Mota")
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<string>("TenVaiTro")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("IdVaiTro");

                    b.ToTable("VaiTros");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.VaiTroNguoiDung", b =>
                {
                    b.Property<int>("IdNguoiDung")
                        .HasColumnType("int");

                    b.Property<int>("IdVaiTro")
                        .HasColumnType("int");

                    b.HasKey("IdNguoiDung", "IdVaiTro");

                    b.HasIndex("IdVaiTro");

                    b.ToTable("VaiTroNguoiDungs");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChiTietChuyenDi", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.ChuyenDi", "ChuyenDi")
                        .WithMany("ChiTietChuyenDis")
                        .HasForeignKey("IdChuyenDi")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.ThuyenVien", "ThuyenVien")
                        .WithMany("ChiTietChuyenDis")
                        .HasForeignKey("IdThuyenvien")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("ChuyenDi");

                    b.Navigation("ThuyenVien");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChiTietPhieuChi", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.PhieuChi", "PhieuChi")
                        .WithMany("ChiTietPhieuChis")
                        .HasForeignKey("IdPhieuChi")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.SanPham", "SanPham")
                        .WithMany("ChiTietPhieuChis")
                        .HasForeignKey("IdSanPham")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("PhieuChi");

                    b.Navigation("SanPham");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChiTietPhieuThu", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.PhieuThu", "PhieuThu")
                        .WithMany("ChiTietPhieuThus")
                        .HasForeignKey("IdPhieuThu")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.Thuysan", "Thuysan")
                        .WithMany("ChiTietPhieuThus")
                        .HasForeignKey("IdThuysan")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("PhieuThu");

                    b.Navigation("Thuysan");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChuyenDi", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.ConTau", "ConTau")
                        .WithMany("ChuyenDis")
                        .HasForeignKey("IdTau")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("ConTau");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ConTau", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.NguoiDung", "NguoiDungQuanLy")
                        .WithMany("TauQuanLy")
                        .HasForeignKey("IdNguoiQuanLy")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("NguoiDungQuanLy");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.GiayPhep", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.ConTau", "ConTau")
                        .WithMany("GiayPheps")
                        .HasForeignKey("IdTau")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("ConTau");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhanQuyenThuyenVien", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.NguoiDung", "NguoiDungChuTau")
                        .WithMany("QuyenDaCap")
                        .HasForeignKey("IdChuTau")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.ThuyenVien", "ThuyenVien")
                        .WithMany("QuyenDuocCap")
                        .HasForeignKey("IdThuyenVien")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("NguoiDungChuTau");

                    b.Navigation("ThuyenVien");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhieuChi", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.ChuyenDi", "ChuyenDi")
                        .WithMany("PhieuChis")
                        .HasForeignKey("IdChuyenDi")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.NhaCungCap", "NhaCungCap")
                        .WithMany("PhieuChis")
                        .HasForeignKey("IdNCC")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ChuyenDi");

                    b.Navigation("NhaCungCap");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhieuThu", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.ChuyenDi", "ChuyenDi")
                        .WithMany("PhieuThus")
                        .HasForeignKey("IdChuyenDi")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.NhaThuMua", "NhaThuMua")
                        .WithMany("PhieuThus")
                        .HasForeignKey("IdNTM")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ChuyenDi");

                    b.Navigation("NhaThuMua");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ThuyenVien", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.ChucVu", "ChucVu")
                        .WithMany("ThuyenViens")
                        .HasForeignKey("IdChucVu")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.NguoiDung", "NguoiDungQuanLy")
                        .WithMany("ThuyenVienQuanLy")
                        .HasForeignKey("IdNguoiQuanLy")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.NguoiDung", "TaiKhoanNguoiDung")
                        .WithOne("ThuyenVienInfo")
                        .HasForeignKey("QuanLyTauThuyen.Models.ThuyenVien", "IdTaiKhoanNguoiDung")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ChucVu");

                    b.Navigation("NguoiDungQuanLy");

                    b.Navigation("TaiKhoanNguoiDung");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.VaiTroNguoiDung", b =>
                {
                    b.HasOne("QuanLyTauThuyen.Models.NguoiDung", "NguoiDung")
                        .WithMany("VaiTroNguoiDungs")
                        .HasForeignKey("IdNguoiDung")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("QuanLyTauThuyen.Models.VaiTro", "VaiTro")
                        .WithMany("VaiTroNguoiDungs")
                        .HasForeignKey("IdVaiTro")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("NguoiDung");

                    b.Navigation("VaiTro");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChucVu", b =>
                {
                    b.Navigation("ThuyenViens");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ChuyenDi", b =>
                {
                    b.Navigation("ChiTietChuyenDis");

                    b.Navigation("PhieuChis");

                    b.Navigation("PhieuThus");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ConTau", b =>
                {
                    b.Navigation("ChuyenDis");

                    b.Navigation("GiayPheps");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.NguoiDung", b =>
                {
                    b.Navigation("QuyenDaCap");

                    b.Navigation("TauQuanLy");

                    b.Navigation("ThuyenVienInfo");

                    b.Navigation("ThuyenVienQuanLy");

                    b.Navigation("VaiTroNguoiDungs");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.NhaCungCap", b =>
                {
                    b.Navigation("PhieuChis");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.NhaThuMua", b =>
                {
                    b.Navigation("PhieuThus");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhieuChi", b =>
                {
                    b.Navigation("ChiTietPhieuChis");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.PhieuThu", b =>
                {
                    b.Navigation("ChiTietPhieuThus");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.SanPham", b =>
                {
                    b.Navigation("ChiTietPhieuChis");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.ThuyenVien", b =>
                {
                    b.Navigation("ChiTietChuyenDis");

                    b.Navigation("QuyenDuocCap");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.Thuysan", b =>
                {
                    b.Navigation("ChiTietPhieuThus");
                });

            modelBuilder.Entity("QuanLyTauThuyen.Models.VaiTro", b =>
                {
                    b.Navigation("VaiTroNguoiDungs");
                });
#pragma warning restore 612, 618
        }
    }
}
