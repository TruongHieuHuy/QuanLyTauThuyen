using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class PhieuThu
    {
        [Key]
        public int IdPhieuThu { get; set; }

        // --- Khóa ngoại liên kết đến Nhà thu mua ---
        public int? IdNTM { get; set; } // Nullable nếu phiếu thu không liên quan đến NTM cụ thể
        [ForeignKey(nameof(IdNTM))]
        public virtual NhaThuMua? NhaThuMua { get; set; }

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

        // Mối quan hệ 1:N - Phiếu thu này có nhiều Chi tiết phiếu thu
        public virtual ICollection<ChiTietPhieuThu> ChiTietPhieuThus { get; set; } = new List<ChiTietPhieuThu>();

        // --- Thuộc tính Chung (for Sync/Audit) ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}