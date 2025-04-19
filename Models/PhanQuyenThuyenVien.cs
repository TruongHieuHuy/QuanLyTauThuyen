using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class PhanQuyenThuyenVien
    {
        [Key] // Surrogate Key
        public int IdPhanQuyen { get; set; }

        // Khóa tự nhiên là (IdChuTau, IdThuyenVien, LoaiDuLieu) - Cần Unique Constraint trong DbContext

        // --- Khóa ngoại liên kết đến Người dùng (Chủ tàu) cấp quyền ---
        public int IdChuTau { get; set; }
        [ForeignKey(nameof(IdChuTau))]
        public virtual NguoiDung NguoiDungChuTau { get; set; } = null!;

        // --- Khóa ngoại liên kết đến Thuyền viên được cấp quyền ---
        public int IdThuyenVien { get; set; }
        [ForeignKey(nameof(IdThuyenVien))]
        public virtual ThuyenVien ThuyenVien { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        // Nên dùng Enum hoặc Lookup table để quản lý giá trị LoaiDuLieu (ví dụ: "PhieuThu", "PhieuChi", "ChuyenDi")
        public string LoaiDuLieu { get; set; }

        [Required]
        public bool QuyenXem { get; set; }

        [Required]
        public bool QuyenThem { get; set; }

        [Required]
        public bool QuyenSua { get; set; }

        [Required]
        public bool QuyenPheDuyet { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}