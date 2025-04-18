using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Data
{
    public class ContextTauCaDb : DbContext
    {
        public ContextTauCaDb(DbContextOptions<ContextTauCaDb> options) : base(options)
        {
        }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<NguoiDungVaiTro> NguoiDungVaiTros { get; set; }
        public DbSet<Tau> Taus { get; set; }
        public DbSet<PhanBoThuyenVien> PhanBoThuyenViens { get; set; }
        public DbSet<GiayPhep> GiayPheps { get; set; }
        public DbSet<ChuyenDi> ChuyenDis { get; set; }
        public DbSet<ChiTietChuyenDi> ChiTietChuyenDis { get; set; }
        public DbSet<NhaThuMua> NhaThuMuas { get; set; }
        public DbSet<PhieuThu> PhieuThus { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<PhieuChi> PhieuChis { get; set; }
        public DbSet<ChiTietPhieuChi> ChiTietPhieuChis { get; set; }
        public DbSet<ChiTietPhieuThu> ChiTietPhieuThus { get; set; }
        public DbSet<Thuysan> Thuysans { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NguoiDungVaiTro>().HasKey(ndvt => new { ndvt.IdNguoiDung, ndvt.IdVaiTro });
            base.OnModelCreating(modelBuilder);
        }
    }
}