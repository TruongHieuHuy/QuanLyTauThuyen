using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ConTau
    {
        [Key]
        public int IdTau { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaSoTau { get; set; }

        // --- Khóa ngoại liên kết đến Người dùng quản lý ---
        // Đây là Người dùng (vai trò Quản lý) sở hữu/quản lý con tàu này trong hệ thống
        public int IdNguoiQuanLy { get; set; }

        [ForeignKey(nameof(IdNguoiQuanLy))]
        public virtual NguoiDung NguoiDungQuanLy { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        public string TenChuTau { get; set; }

        [MaxLength(50)]
        public string? CongSuatMay { get; set; }

        public decimal? ChieuDai { get; set; }

        public DateTime? NgayDangKiem { get; set; }

        [MaxLength(50)]
        public string? Trangthai { get; set; }

        // --- Navigation Properties ---
        public virtual ICollection<ChuyenDi> ChuyenDis { get; set; } = new List<ChuyenDi>();

        public virtual ICollection<GiayPhep> GiayPheps { get; set; } = new List<GiayPhep>();

        // Mối quan hệ 1:N - Các thuyền viên được gán cố định cho tàu này (nếu có nghiệp vụ này)
        // Nếu chỉ lưu thuyền viên theo chuyến đi, không cần property này ở đây và FK ở ThuyenVien
        // public virtual ICollection<ThuyenVien> ThuyenVienGanTau { get; set; } = new List<ThuyenVien>();

        // --- Thuộc tính Chung (cho Sync/Audit) ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}