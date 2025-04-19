using QuanLyTauThuyen.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ThuyenVien
    {
        [Key]
        public int IdThuyenVien { get; set; }

        [Required]
        [MaxLength(150)]
        public string TenThuyenVien { get; set; }

        // --- Khóa ngoại liên kết đến Chức vụ ---
        public int IdChucVu { get; set; }

        [ForeignKey(nameof(IdChucVu))]
        public virtual ChucVu ChucVu { get; set; } = null!;

        [MaxLength(20)]
        public string? CCCD { get; set; }

        [MaxLength(11)]
        public string? SDT { get; set; }

        [MaxLength(250)]
        public string? DiaChi { get; set; }

        public byte[]? HinhAnh { get; set; }

        // --- Khóa ngoại liên kết đến Người dùng quản lý ---

        public int IdNguoiQuanLy { get; set; }

        [ForeignKey(nameof(IdNguoiQuanLy))]
        public virtual NguoiDung NguoiDungQuanLy { get; set; } = null!;

        // --- Khóa ngoại liên kết đến tài khoản đăng nhập của chính Thuyền viên này ---
        // Nếu thuyền viên này có tài khoản để sử dụng ứng dụng (vai trò ThuyenVien)
        public int? IdTaiKhoanNguoiDung { get; set; }

        [ForeignKey(nameof(IdTaiKhoanNguoiDung))]
        public virtual NguoiDung? TaiKhoanNguoiDung { get; set; } // Navigation Property tới tài khoản đăng nhập

        // --- Navigation Properties ---
        // Mối quan hệ M:N với ChuyenDi thông qua bảng ChiTietChuyenDi
        public virtual ICollection<ChiTietChuyenDi> ChiTietChuyenDis { get; set; } = new List<ChiTietChuyenDi>();

        // Mối quan hệ 1:N - Các quyền mà thuyền viên này được Chủ tàu gán (được cấp)
        public virtual ICollection<PhanQuyenThuyenVien> QuyenDuocCap { get; set; } = new List<PhanQuyenThuyenVien>();

        // Mối quan hệ N:1 - Thuyền viên thuộc 1 chức vụ (Navigation Property đã có qua FK IdChucVu)
        // public virtual ChucVu ChucVu { get; set; } // Đã khai báo ở trên

        // Mối quan hệ N:1 - Thuyền viên được quản lý bởi 1 Chủ tàu (Navigation Property đã có qua FK IdNguoiQuanLy)
        // public virtual NguoiDung NguoiDungQuanLy { get; set; } // Đã khai báo ở trên

        // --- Thuộc tính Chung (for Sync/Audit) ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}