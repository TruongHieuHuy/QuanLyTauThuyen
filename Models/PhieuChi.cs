using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    // Bảng 9: PhieuChi (Expense Receipt)
    public class PhieuChi
    {
        [Key]
        public int IdPhieuChi { get; set; }

        // --- Khóa ngoại liên kết đến Chuyến đi ---
        public int? IdChuyenDi { get; set; }
        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi? ChuyenDi { get; set; }

        // --- Khóa ngoại liên kết đến Nhà cung cấp ---
        public int? IdNCC { get; set; }
        [ForeignKey(nameof(IdNCC))]
        public virtual NhaCungCap? NhaCungCap { get; set; }

        [Required]
        public DateTime NgayLapPhieuChi { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "nvarchar(255)")]
        public string LyDoChi { get; set; } = null!;

        [MaxLength(50)]
        public string? SoHoaDonChi { get; set; } // Unique if not null

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTienChi { get; set; } = 0;

        [MaxLength(100)]
        public string? HinhThucThanhToanChi { get; set; }

        [Required]
        [MaxLength(50)]
        public string TrangThaiPhieuChi { get; set; } = "Chưa thanh toán";

        [Column(TypeName = "ntext")]
        public string? GhiChuPhieuChi { get; set; }

        // --- Navigation Properties ---

        // Mối quan hệ 1:N - Phiếu chi này có nhiều Chi tiết phiếu chi
        public virtual ICollection<ChiTietPhieuChi> ChiTietPhieuChis { get; set; } = new List<ChiTietPhieuChi>();
    }
}