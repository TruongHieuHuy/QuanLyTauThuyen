using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Modals;

namespace QuanLyTauThuyen.Data
{
    public class ContextTauCaDb : DbContext
    {
        public ContextTauCaDb(DbContextOptions<ContextTauCaDb> options) : base(options)
        {
        }

        public ContextTauCaDb() : base(new DbContextOptionsBuilder<ContextTauCaDb>()
            .UseSqlServer("Server=DESKTOP-LBM98AQ\\DINHQUY;Database=QuanLyTauThuyen;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options)
        {
        }

        public DbSet<ChucVu> ChucVus { get; set; }
        public DbSet<ThuyenVien> ThuyenViens { get; set; }
        public DbSet<ConTau> ConTaus { get; set; }
        public DbSet<GiayPhep> GiayPheps { get; set; }
        public DbSet<ChuyenDi> ChuyenDis { get; set; }
        public DbSet<ChiTietChuyenDi> ChiTietChuyenDis { get; set; }
        public DbSet<NhaThuMua> NhaThuMuas { get; set; }
        public DbSet<PhanLoai> PhanLoais { get; set; }
        public DbSet<PhieuThu> PhieuThus { get; set; }
        public DbSet<Thuysan> Thuysans { get; set; }
        public DbSet<ChitietPhieuThu> ChitietPhieuThus { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<PhieuChi> PhieuChis { get; set; }
        public DbSet<ChiTietPhieuChi> ChiTietPhieuChis { get; set; }
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-LBM98AQ\\DINHQUY;Database=QuanLyTauThuyen;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Define relationships and constraints
            modelBuilder.Entity<ThuyenVien>()
                .HasOne<ChucVu>()
                .WithMany()
                .HasForeignKey(tv => tv.IdChucVu);

            modelBuilder.Entity<GiayPhep>()
                .HasOne<ConTau>()
                .WithMany()
                .HasForeignKey(gp => gp.IdTau);

            modelBuilder.Entity<ChuyenDi>()
                .HasOne<GiayPhep>()
                .WithMany()
                .HasForeignKey(cd => cd.IdGiayPhep);

            modelBuilder.Entity<ChuyenDi>()
                .HasOne<ConTau>()
                .WithMany()
                .HasForeignKey(cd => cd.IdTau);

            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasOne<ChuyenDi>()
                .WithMany()
                .HasForeignKey(ctcd => ctcd.IdChuyenDi);

            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasOne<ThuyenVien>()
                .WithMany()
                .HasForeignKey(ctcd => ctcd.IdThuyenVien);

            modelBuilder.Entity<PhieuThu>()
                .HasOne<NhaThuMua>()
                .WithMany()
                .HasForeignKey(pt => pt.IdNTM);

            modelBuilder.Entity<PhieuThu>()
                .HasOne<ChuyenDi>()
                .WithMany()
                .HasForeignKey(pt => pt.IdChuyenDi);

            modelBuilder.Entity<PhieuThu>()
                .HasOne<PhanLoai>()
                .WithMany()
                .HasForeignKey(pt => pt.IdPhanLoai);

            modelBuilder.Entity<ChitietPhieuThu>()
                .HasOne<PhieuThu>()
                .WithMany()
                .HasForeignKey(ctpt => ctpt.IdPhieuThu);

            modelBuilder.Entity<ChitietPhieuThu>()
                .HasOne<Thuysan>()
                .WithMany()
                .HasForeignKey(ctpt => ctpt.IdThuysan);

            modelBuilder.Entity<PhieuChi>()
                .HasOne<NhaCungCap>()
                .WithMany()
                .HasForeignKey(pc => pc.IdNCC);

            modelBuilder.Entity<PhieuChi>()
                .HasOne<ChuyenDi>()
                .WithMany()
                .HasForeignKey(pc => pc.IdChuyenDi);

            modelBuilder.Entity<PhieuChi>()
                .HasOne<PhanLoai>()
                .WithMany()
                .HasForeignKey(pc => pc.IdPhanLoai);

            modelBuilder.Entity<ChiTietPhieuChi>()
                .HasOne<PhieuChi>()
                .WithMany()
                .HasForeignKey(ctpc => ctpc.IdPhieuChi);

            modelBuilder.Entity<NguoiDung>()
                .HasOne<VaiTro>()
                .WithMany()
                .HasForeignKey(nd => nd.IdVaiTro);
        }
    }
}