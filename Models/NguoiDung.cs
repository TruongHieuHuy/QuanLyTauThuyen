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

        // Mối quan hệ 1:1 (hoặc 1:0..1) - Nếu người dùng này là tài khoản đăng nhập của 1 thuyền viên cụ thể
        // ThuyenVienInfoId trong ThuyenVien sẽ là FK trỏ về đây (hoặc dùng IdTaiKhoanNguoiDung)
        // Cần cấu hình trong DbContext để thiết lập mối quan hệ 1:0..1 hoặc 1:1
        // public virtual ThuyenVien? ThuyenVienInfo { get; set; }
        // Navigation property này sẽ được định nghĩa ở phía ThuyenVien với tên TaiKhoanNguoiDung

        // Mối quan hệ 1:N - Người dùng này (là Chủ tàu) đã cấp các quyền chi tiết cho các thuyền viên khác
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