using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class NguoiDung
    {
        [Key]
        public int IdNguoiDung { get; set; }

        [Required]
        [MaxLength(100)]
        public string TaiKhoan { get; set; }

        [Required]
        public string MatKhau { get; set; }

        [Required]
        [MaxLength(150)]
        public string HoTen { get; set; }

        public DateTime? NgayThangNamSinh { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(11)]
        public string? SDT { get; set; }

        public virtual ThuyenVien? ThuyenVienInfo { get; set; }

        // --- Navigation Properties ---
        public virtual ICollection<VaiTroNguoiDung> VaiTroNguoiDungs { get; set; } = new List<VaiTroNguoiDung>();

        public virtual ICollection<ConTau> TauQuanLy { get; set; } = new List<ConTau>();

        public virtual ICollection<ThuyenVien> ThuyenVienQuanLy { get; set; } = new List<ThuyenVien>();

        public virtual ICollection<PhanQuyenThuyenVien> QuyenDaCap { get; set; } = new List<PhanQuyenThuyenVien>();

        // --- Thuộc tính Chung (cho Sync/Audit) ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public int CreatedBy { get; set; } // FK tới NguoiDung tạo
        // public int LastModifiedBy { get; set; } // FK tới NguoiDung cập nhật cuối
        // public bool IsDeleted { get; set; } = false; // Soft delete
        // public byte[]? RowVersion { get; set; } // Dùng cho optimistic concurrency hoặc sync
    }
}