using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore.Metadata; //Sử dụng namespace chứa các Models đã định nghĩa

namespace QuanLyTauThuyen.Data
{
    public class ContextTauCaDb : DbContext
    {
        // Constructor để sử dụng Dependency Injection cho DbContextOptions
        public ContextTauCaDb(DbContextOptions<ContextTauCaDb> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer();
            }
        }

        // Định nghĩa các DbSet cho từng Model
        public DbSet<NguoiDung> NguoiDungs { get; set; } = null!; // null! để tránh warning CS8618

        public DbSet<VaiTro> VaiTros { get; set; } = null!;

        // Sử dụng tên Model VaiTroNguoiDung thay vì NguoiDungVaiTro
        public DbSet<VaiTroNguoiDung> VaiTroNguoiDungs { get; set; } = null!;

        // Sử dụng tên Model ConTau thay vì Tau, DbSet là ConTaus (số nhiều)
        public DbSet<ConTau> ConTaus { get; set; } = null!;

        // Sử dụng tên Model PhanQuyenThuyenVien thay vì PhanBoThuyenVien, DbSet là PhanQuyenThuyenViens
        public DbSet<PhanQuyenThuyenVien> PhanQuyenThuyenViens { get; set; } = null!;

        public DbSet<GiayPhep> GiayPheps { get; set; } = null!;
        public DbSet<ChuyenDi> ChuyenDis { get; set; } = null!;
        public DbSet<ChiTietChuyenDi> ChiTietChuyenDis { get; set; } = null!;
        public DbSet<NhaThuMua> NhaThuMuas { get; set; } = null!;
        public DbSet<PhieuThu> PhieuThus { get; set; } = null!;
        public DbSet<NhaCungCap> NhaCungCaps { get; set; } = null!;
        public DbSet<PhieuChi> PhieuChis { get; set; } = null!;
        public DbSet<ChiTietPhieuChi> ChiTietPhieuChis { get; set; } = null!;
        // DbSet ChiTietPhieuThu đã có ở trên, không cần lặp lại
        // public DbSet<ChiTietPhieuThu> ChiTietPhieuThus { get; set; }

        public DbSet<Thuysan> Thuysans { get; set; } = null!;
        public DbSet<SanPham> SanPhams { get; set; } = null!;
        public DbSet<ThuyenVien> ThuyenViens { get; set; } = null!; // Thiếu DbSet cho ThuyenVien trong code cũ
        public DbSet<ChucVu> ChucVus { get; set; } = null!; // Thiếu DbSet cho ChucVu trong code cũ

        // Phương thức cấu hình Model và mối quan hệ
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình Khóa kết hợp cho bảng VaiTroNguoiDung (UserRole)
            modelBuilder.Entity<VaiTroNguoiDung>()
                .HasKey(ndvt => new { ndvt.IdNguoiDung, ndvt.IdVaiTro });

            // Cấu hình mối quan hệ M:N giữa NguoiDung và VaiTro
            modelBuilder.Entity<VaiTroNguoiDung>()
                .HasOne(ndvt => ndvt.NguoiDung) // VaiTroNguoiDung có 1 NguoiDung
                .WithMany(nd => nd.VaiTroNguoiDungs) // NguoiDung có nhiều VaiTroNguoiDung
                .HasForeignKey(ndvt => ndvt.IdNguoiDung); // FK trong VaiTroNguoiDung trỏ về NguoiDung

            modelBuilder.Entity<VaiTroNguoiDung>()
                .HasOne(ndvt => ndvt.VaiTro) // VaiTroNguoiDung có 1 VaiTro
                .WithMany(v => v.VaiTroNguoiDungs) // VaiTro có nhiều VaiTroNguoiDung
                .HasForeignKey(ndvt => ndvt.IdVaiTro); // FK trong VaiTroNguoiDung trỏ về VaiTro

            // --- Cấu hình Unique Constraints ---
            modelBuilder.Entity<NguoiDung>()
                .HasIndex(nd => nd.TaiKhoan) // Index cho TaiKhoan
                .IsUnique(); // Đảm bảo TaiKhoan là duy nhất

            modelBuilder.Entity<NguoiDung>()
                .HasIndex(nd => nd.Email) // Index cho Email
                .IsUnique(); // Đảm bảo Email là duy nhất

            modelBuilder.Entity<ConTau>()
               .HasIndex(ct => ct.MaSoTau) // Index cho MaSoTau
               .IsUnique(); // Đảm bảo MaSoTau là duy nhất

            modelBuilder.Entity<ThuyenVien>()
                .HasIndex(tv => tv.CCCD) // Index cho CCCD
                .IsUnique(); // Đảm bảo CCCD là duy nhất

            modelBuilder.Entity<ChucVu>()
                .HasIndex(cv => cv.TenChucVu) // Index cho TenChucVu
                .IsUnique(); // Đảm bảo TenChucVu là duy nhất

            modelBuilder.Entity<NhaThuMua>()
                .HasIndex(ntm => ntm.TenNTM) // Index cho TenNTM
                .IsUnique(); // Đảm bảo TenNTM là duy nhất

            modelBuilder.Entity<NhaCungCap>()
                .HasIndex(ncc => ncc.TenNCC) // Index cho TenNCC
                .IsUnique(); // Đảm bảo TenNCC là duy nhất

            modelBuilder.Entity<Thuysan>()
                .HasIndex(ts => ts.TenThuysan) // Index cho TenThuysan
                .IsUnique(); // Đảm bảo TenThuysan là duy nhất

            modelBuilder.Entity<SanPham>()
                .HasIndex(sp => sp.TenSanPham) // Index cho TenSanPham
                .IsUnique(); // Đảm bảo TenSanPham là duy nhất

            // --- Cấu hình các mối quan hệ sử dụng IdNguoiQuanLy và IdTaiKhoanNguoiDung ---

            // Mối quan hệ 1:N giữa NguoiDung (là Chủ tàu) và ConTau (Tàu được quản lý)
            modelBuilder.Entity<ConTau>()
                .HasOne(ct => ct.NguoiDungQuanLy) // Mỗi ConTau có 1 NguoiDung quản lý
                .WithMany(nd => nd.TauQuanLy) // Mỗi NguoiDung (Quản lý) quản lý nhiều ConTau
                .HasForeignKey(ct => ct.IdNguoiQuanLy) // FK trong ConTau trỏ về NguoiDung
                                                       // Optional: Cấu hình hành vi khi xóa Người dùng quản lý.
                                                       // Default là Cascade, có thể đổi thành Restrict hoặc SetNull nếu IdNguoiQuanLy cho phép null
                .OnDelete(DeleteBehavior.Restrict); // Ví dụ: Không cho xóa Chủ tàu nếu còn tàu đang quản lý

            // Mối quan hệ 1:N giữa NguoiDung (là Chủ tàu) và ThuyenVien (Thuyền viên được quản lý)
            modelBuilder.Entity<ThuyenVien>()
                .HasOne(tv => tv.NguoiDungQuanLy) // Mỗi ThuyenVien có 1 NguoiDung quản lý
                .WithMany(nd => nd.ThuyenVienQuanLy) // Mỗi NguoiDung (Quản lý) quản lý nhiều ThuyenVien
                .HasForeignKey(tv => tv.IdNguoiQuanLy) // FK trong ThuyenVien trỏ về NguoiDung
                .OnDelete(DeleteBehavior.Restrict); // Ví dụ: Không cho xóa Chủ tàu nếu còn thuyền viên đang quản lý

            // Mối quan hệ 1:0..1 giữa NguoiDung (là tài khoản đăng nhập) và ThuyenVien (thông tin chi tiết)
            // Một NguoiDung CÓ THỂ là tài khoản của 1 ThuyenVien (hoặc không)
            // Một ThuyenVien CÓ THỂ có 1 tài khoản NguoiDung liên kết (hoặc không)
            modelBuilder.Entity<ThuyenVien>()
                .HasOne(tv => tv.TaiKhoanNguoiDung) // Mỗi ThuyenVien có 0 hoặc 1 TaiKhoanNguoiDung
                .WithOne(nd => nd.ThuyenVienInfo) // Mỗi NguoiDung có 0 hoặc 1 ThuyenVien liên kết
                .HasForeignKey<ThuyenVien>(tv => tv.IdTaiKhoanNguoiDung) // FK trong ThuyenVien trỏ về NguoiDung
                .IsRequired(false) // IdTaiKhoanNguoiDung là Nullable
                .OnDelete(DeleteBehavior.SetNull); // Khi xóa tài khoản người dùng, IdTaiKhoanNguoiDung trong ThuyenVien thành NULL

            // Mối quan hệ M:N giữa ChuyenDi và ThuyenVien thông qua bảng ChiTietChuyenDi
            // ChiTietChuyenDi có Khóa tự nhiên (IdChuyenDi, IdThuyenvien) - Cần Unique Constraint
            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasIndex(ctcd => new { ctcd.IdChuyenDi, ctcd.IdThuyenvien })
                .IsUnique();

            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasOne(ctcd => ctcd.ChuyenDi) // Mỗi ChiTietChuyenDi thuộc 1 ChuyenDi
                .WithMany(cd => cd.ChiTietChuyenDis) // Mỗi ChuyenDi có nhiều ChiTietChuyenDi
                .HasForeignKey(ctcd => ctcd.IdChuyenDi); // FK trong ChiTietChuyenDi trỏ về ChuyenDi

            modelBuilder.Entity<ChiTietChuyenDi>()
                .HasOne(ctcd => ctcd.ThuyenVien) // Mỗi ChiTietChuyenDi là về 1 ThuyenVien
                .WithMany(tv => tv.ChiTietChuyenDis) // Mỗi ThuyenVien tham gia nhiều ChiTietChuyenDi
                .HasForeignKey(ctcd => ctcd.IdThuyenvien); // FK trong ChiTietChuyenDi trỏ về ThuyenVien

            // Mối quan hệ M:N giữa NguoiDung (là Chủ tàu cấp quyền) và ThuyenVien (được cấp quyền)
            // thông qua bảng PhanQuyenThuyenVien
            // PhanQuyenThuyenVien có Khóa tự nhiên (IdChuTau, IdThuyenVien, LoaiDuLieu) - Cần Unique Constraint
            modelBuilder.Entity<PhanQuyenThuyenVien>()
                .HasIndex(pqtv => new { pqtv.IdChuTau, pqtv.IdThuyenVien, pqtv.LoaiDuLieu })
                .IsUnique();

            modelBuilder.Entity<PhanQuyenThuyenVien>()
                .HasOne(pqtv => pqtv.NguoiDungChuTau) // Mỗi PhanQuyenThuyenVien được cấp bởi 1 NguoiDung (Chủ tàu)
                .WithMany(nd => nd.QuyenDaCap) // Mỗi NguoiDung (Chủ tàu) cấp nhiều PhanQuyenThuyenVien
                .HasForeignKey(pqtv => pqtv.IdChuTau) // FK trong PhanQuyenThuyenVien trỏ về NguoiDung
                .OnDelete(DeleteBehavior.Cascade); // Khi xóa Chủ tàu, xóa luôn các quyền họ đã cấp (hoặc SetNull nếu FK nullable)

            modelBuilder.Entity<PhanQuyenThuyenVien>()
                .HasOne(pqtv => pqtv.ThuyenVien) // Mỗi PhanQuyenThuyenVien là cho 1 ThuyenVien
                .WithMany(tv => tv.QuyenDuocCap) // Mỗi ThuyenVien được cấp nhiều PhanQuyenThuyenVien
                .HasForeignKey(pqtv => pqtv.IdThuyenVien) // FK trong PhanQuyenThuyenVien trỏ về ThuyenVien
                .OnDelete(DeleteBehavior.Cascade); // Khi xóa Thuyền viên, xóa luôn các quyền của họ

            // --- Cấu hình hành vi xóa mặc định cho các mối quan hệ khác ---
            // EF Core mặc định là Cascade Delete. Điều này có nghĩa là khi bạn xóa một entity cha,
            // các entity con liên quan sẽ tự động bị xóa.
            // Ví dụ: Xóa ChuyenDi sẽ xóa tất cả ChiTietChuyenDi liên quan.
            // Xóa PhieuThu sẽ xóa tất cả ChiTietPhieuThu liên quan.
            // Xóa PhieuChi sẽ xóa tất cả ChiTietPhieuChi liên quan.
            // Xóa Tàu sẽ xóa tất cả GiayPhep và ChuyenDi liên quan.
            // Xóa ChuyenDi sẽ xóa tất cả PhieuThu và PhieuChi liên quan.
            // HÀNH VI NÀY CẦN ĐƯỢC KIỂM TRA KỸ LƯỠNG ĐỂ ĐẢM BẢO PHÙ HỢP VỚI NGHIỆP VỤ THỰC TẾ.
            // Nếu muốn thay đổi, dùng .OnDelete(...) cho từng mối quan hệ.
            // Ví dụ: modelBuilder.Entity<ChuyenDi>().HasMany(cd => cd.PhieuThus).WithOne(...).OnDelete(DeleteBehavior.Restrict);

            // Vô hiệu hóa hành vi xóa CASCADE trên tất cả mối quan hệ theo mặc định
            // (Trừ những cái đã cấu hình rõ ràng ở trên như PhanQuyenThuyenVien)
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Sau khi cấu hình tất cả các mối quan hệ và ràng buộc tùy chỉnh,
            // gọi base.OnModelCreating để EF Core hoàn tất cấu hình dựa trên conventions và Data Annotations
            base.OnModelCreating(modelBuilder);
        }

        // OnConfiguring - Có thể cấu hình chuỗi kết nối ở đây nếu không dùng DI
        /*
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Ví dụ cấu hình cho SQL Server
            optionsBuilder.UseSqlServer("Server=your_server;Database=YourDbName;User Id=your_user;Password=your_password;");

            // Ví dụ cấu hình cho SQLite
            // optionsBuilder.UseSqlite("Data Source=your_local_db.db");
        }
        */
    }
}