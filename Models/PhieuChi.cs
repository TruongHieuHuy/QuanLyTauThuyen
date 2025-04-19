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

        // --- Khóa ngoại liên kết đến Nhà cung cấp ---
        public int? IdNCC { get; set; } // Nullable nếu phiếu chi không liên quan đến NCC cụ thể
        [ForeignKey(nameof(IdNCC))]
        public virtual NhaCungCap? NhaCungCap { get; set; }

        // --- Khóa ngoại liên kết đến Chuyến đi ---
        public int IdChuyenDi { get; set; }
        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi ChuyenDi { get; set; } = null!; // Navigation Property tới Chuyến đi

        [Required]
        [MaxLength(50)]
        public string TrangThai { get; set; } // Ví dụ: "Nháp", "Đã gửi", "Đã duyệt"

        [Required]
        public DateTime Ngay { get; set; } // Ngày lập phiếu

        // --- Navigation Properties ---

        // Mối quan hệ 1:N - Phiếu chi này có nhiều Chi tiết phiếu chi
        public virtual ICollection<ChiTietPhieuChi> ChiTietPhieuChis { get; set; } = new List<ChiTietPhieuChi>();

        // --- Thuộc tính Chung (for Sync/Audit) ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}