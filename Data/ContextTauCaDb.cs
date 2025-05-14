using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Data
{
    public class ContextTauCaDb : DbContext
    {
        public ContextTauCaDb(DbContextOptions<ContextTauCaDb> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=DESKTOP-LBM98AQ\\DINHQUY;Database=QuanLyTauThuyen;Trusted_Connection=True;Encrypt=False"
                );
            }
        }

        public class ContextTauCaDbFactory : IDesignTimeDbContextFactory<ContextTauCaDb>
        {
            public ContextTauCaDb CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<ContextTauCaDb>();
                optionsBuilder.UseSqlServer(
                    "Server=DESKTOP-LBM98AQ\\DINHQUY;Database=QuanLyTauThuyen;Trusted_Connection=True;Encrypt=False"
                );

                return new ContextTauCaDb(optionsBuilder.Options);
            }
        }

        public DbSet<NguoiDung> NguoiDungs { get; set; } = null!;
        public DbSet<VaiTro> VaiTros { get; set; } = null!;
        public DbSet<VaiTroNguoiDung> VaiTroNguoiDungs { get; set; } = null!;
        public DbSet<ConTau> ConTaus { get; set; } = null!;
        public DbSet<GiayPhep> GiayPheps { get; set; } = null!;
        public DbSet<ChuyenDi> ChuyenDis { get; set; } = null!;
        public DbSet<ChiTietChuyenDi> ChiTietChuyenDis { get; set; } = null!;
        public DbSet<NhaThuMua> NhaThuMuas { get; set; } = null!;
        public DbSet<PhieuThu> PhieuThus { get; set; } = null!;
        public DbSet<NhaCungCap> NhaCungCaps { get; set; } = null!;
        public DbSet<PhieuChi> PhieuChis { get; set; } = null!;
        public DbSet<ChiTietPhieuChi> ChiTietPhieuChis { get; set; } = null!;
        public DbSet<ThuySan> Thuysans { get; set; } = null!;
        public DbSet<SanPham> SanPhams { get; set; } = null!;
        public DbSet<ThuyenVien> ThuyenViens { get; set; } = null!;
        public DbSet<ChucVu> ChucVus { get; set; } = null!;
        public DbSet<ChiTietNhatKyKhaiThac> ChiTietNhatKyKhaiThacs { get; set; } = null!;
        public DbSet<ChungChi> ChungChis { get; set; } = null!;
        public DbSet<HopDongLaoDong> HopDongLaoDongs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Unique Constraints ---
            modelBuilder.Entity<NguoiDung>()
                .HasIndex(nd => nd.TaiKhoan).IsUnique();
            modelBuilder.Entity<NguoiDung>()
                .HasIndex(nd => nd.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
            modelBuilder.Entity<VaiTro>()
                .HasIndex(vt => vt.TenVaiTro).IsUnique();
            modelBuilder.Entity<ConTau>()
                .HasIndex(ct => ct.SoDangKy).IsUnique();
            modelBuilder.Entity<ThuyenVien>()
                .HasIndex(tv => tv.CCCD).IsUnique().HasFilter("[CCCD] IS NOT NULL");
            modelBuilder.Entity<ThuyenVien>()
                .HasIndex(tv => tv.IdNguoiDung_ThuyenVien).IsUnique().HasFilter("[IdNguoiDung_ThuyenVien] IS NOT NULL");
            modelBuilder.Entity<ChucVu>()
                .HasIndex(cv => cv.TenChucVu).IsUnique();
            modelBuilder.Entity<NhaThuMua>()
                .HasIndex(ntm => ntm.TenNTM).IsUnique();
            modelBuilder.Entity<NhaCungCap>()
                .HasIndex(ncc => ncc.TenNCC).IsUnique();
            modelBuilder.Entity<ThuySan>()
                .HasIndex(ts => ts.TenThuySan).IsUnique();
            modelBuilder.Entity<SanPham>()
                .HasIndex(sp => sp.TenSanPham).IsUnique();
            modelBuilder.Entity<VaiTroNguoiDung>()
                .HasKey(vtnd => new { vtnd.IdNguoiDung, vtnd.IdVaiTro });
            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasIndex(ctcd => new { ctcd.IdChuyenDi, ctcd.IdThuyenVien }).IsUnique();
            modelBuilder.Entity<ChiTietNhatKyKhaiThac>()
                .HasIndex(ctnkt => new { ctnkt.IdNhatKyKhaiThac, ctnkt.IdThuySan }).IsUnique();
            modelBuilder.Entity<ChiTietPhieuThu>()
                .HasIndex(ctpt => new { ctpt.IdPhieuThu, ctpt.IdThuySan }).IsUnique();
            modelBuilder.Entity<ChiTietPhieuChi>()
                .HasIndex(ctpc => new { ctpc.IdPhieuChi, ctpc.IdSanPham }).IsUnique().HasFilter("[IdSanPham] IS NOT NULL");
            modelBuilder.Entity<ChiTietPhieuChi>()
                .HasIndex(ctpc => new { ctpc.IdPhieuChi, ctpc.TenHangMucChi }).IsUnique();
            modelBuilder.Entity<GiayPhep>()
                .HasIndex(gp => new { gp.IdTau, gp.TenGiayPhep, gp.SoGiayPhep }).IsUnique();
            modelBuilder.Entity<ChungChi>()
                .HasIndex(cc => new { cc.IdThuyenVien, cc.SoChungChi }).IsUnique();
            modelBuilder.Entity<PhieuThu>()
                .HasIndex(pt => pt.SoHoaDonThu).IsUnique().HasFilter("[SoHoaDonThu] IS NOT NULL");
            modelBuilder.Entity<PhieuChi>()
                .HasIndex(pc => pc.SoHoaDonChi).IsUnique().HasFilter("[SoHoaDonChi] IS NOT NULL");

            // --- Relationships ---
            modelBuilder.Entity<VaiTroNguoiDung>()
                .HasOne(vtnd => vtnd.NguoiDung)
                .WithMany(nd => nd.VaiTroNguoiDungs)
                .HasForeignKey(vtnd => vtnd.IdNguoiDung);
            modelBuilder.Entity<VaiTroNguoiDung>()
                .HasOne(vtnd => vtnd.VaiTro)
                .WithMany(vt => vt.VaiTroNguoiDungs)
                .HasForeignKey(vtnd => vtnd.IdVaiTro);
            modelBuilder.Entity<ConTau>()
                .HasOne(ct => ct.ChuTau)
                .WithMany(nd => nd.TauChuTau)
                .HasForeignKey(ct => ct.IdNguoiDung_ChuTau)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<GiayPhep>()
                .HasOne(gp => gp.ConTau)
                .WithMany(ct => ct.GiayPheps)
                .HasForeignKey(gp => gp.IdTau)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ThuyenVien>()
                .HasOne(tv => tv.ChucVu)
                .WithMany(cv => cv.ThuyenViens)
                .HasForeignKey(tv => tv.IdChucVu)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ThuyenVien>()
                .HasOne(tv => tv.TaiKhoanNguoiDung)
                .WithOne(nd => nd.ThuyenVienInfo)
                .HasForeignKey<ThuyenVien>(tv => tv.IdNguoiDung_ThuyenVien)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChungChi>()
                .HasOne(cc => cc.ThuyenVien)
                .WithMany(tv => tv.ChungChis)
                .HasForeignKey(cc => cc.IdThuyenVien)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChuyenDi>()
                .HasOne(cd => cd.ConTau)
                .WithMany(ct => ct.ChuyenDis)
                .HasForeignKey(cd => cd.IdTau)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChuyenDi>()
                .HasOne(cd => cd.ThuyenTruong)
                .WithMany()
                .HasForeignKey(cd => cd.IdThuyenTruong)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasOne(ctcd => ctcd.ChuyenDi)
                .WithMany(cd => cd.ChiTietChuyenDis)
                .HasForeignKey(ctcd => ctcd.IdChuyenDi)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasOne(ctcd => ctcd.ThuyenVien)
                .WithMany(tv => tv.ChiTietChuyenDis)
                .HasForeignKey(ctcd => ctcd.IdThuyenVien)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<NhatKyKhaiThac>()
                .HasOne(nkkt => nkkt.ChuyenDi)
                .WithMany(cd => cd.NhatKyKhaiThacs)
                .HasForeignKey(nkkt => nkkt.IdChuyenDi)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<NhatKyKhaiThac>()
                .HasOne(nkkt => nkkt.NguoiGhiNhatKy)
                .WithMany()
                .HasForeignKey(nkkt => nkkt.IdNguoiGhiNhatKy)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietNhatKyKhaiThac>()
                .HasOne(ctnkt => ctnkt.NhatKyKhaiThac)
                .WithMany(nkkt => nkkt.ChiTietNhatKyKhaiThacs)
                .HasForeignKey(ctnkt => ctnkt.IdNhatKyKhaiThac)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietNhatKyKhaiThac>()
                .HasOne(ctnkt => ctnkt.ThuySan)
                .WithMany(ts => ts.ChiTietNhatKyKhaiThacs)
                .HasForeignKey(ctnkt => ctnkt.IdThuySan)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PhieuThu>()
                .HasOne(pt => pt.ChuyenDi)
                .WithMany(cd => cd.PhieuThus)
                .HasForeignKey(pt => pt.IdChuyenDi)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PhieuThu>()
                .HasOne(pt => pt.NhaThuMua)
                .WithMany(ntm => ntm.PhieuThus)
                .HasForeignKey(pt => pt.IdNTM)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietPhieuThu>()
                .HasOne(ctpt => ctpt.PhieuThu)
                .WithMany(pt => pt.ChiTietPhieuThus)
                .HasForeignKey(ctpt => ctpt.IdPhieuThu)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietPhieuThu>()
                .HasOne(ctpt => ctpt.ThuySan)
                .WithMany(ts => ts.ChiTietPhieuThus)
                .HasForeignKey(ctpt => ctpt.IdThuySan)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PhieuChi>()
                .HasOne(pc => pc.ChuyenDi)
                .WithMany(cd => cd.PhieuChis)
                .HasForeignKey(pc => pc.IdChuyenDi)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PhieuChi>()
                .HasOne(pc => pc.NhaCungCap)
                .WithMany(ncc => ncc.PhieuChis)
                .HasForeignKey(pc => pc.IdNCC)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietPhieuChi>()
                .HasOne(ctpc => ctpc.PhieuChi)
                .WithMany(pc => pc.ChiTietPhieuChis)
                .HasForeignKey(ctpc => ctpc.IdPhieuChi)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChiTietPhieuChi>()
                .HasOne(ctpc => ctpc.SanPham)
                .WithMany(sp => sp.ChiTietPhieuChis)
                .HasForeignKey(ctpc => ctpc.IdSanPham)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            // HopDongLaoDong - NguoiDung (N:1)
            modelBuilder.Entity<HopDongLaoDong>()
                .HasOne(hd => hd.NguoiDung)
                .WithMany(nd => nd.HopDongLaoDongs)
                .HasForeignKey(hd => hd.IdNguoiDung)
                .OnDelete(DeleteBehavior.Restrict);
            // HopDongLaoDong - ThuyenVien (N:1)
            modelBuilder.Entity<HopDongLaoDong>()
                .HasOne(hd => hd.ThuyenVien)
                .WithMany(tv => tv.HopDongLaoDongs)
                .HasForeignKey(hd => hd.IdThuyenVien)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}