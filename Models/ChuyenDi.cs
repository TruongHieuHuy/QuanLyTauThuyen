using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    // Bảng 3: ChuyenDi (Trip)
    public class ChuyenDi
    {
        [Key]
        public int IdChuyenDi { get; set; }

        [Required]
        public int IdTau { get; set; }

        [ForeignKey(nameof(IdTau))]
        public virtual ConTau ConTau { get; set; } = null!;

        public int? IdThuyenTruong { get; set; }

        [ForeignKey(nameof(IdThuyenTruong))]
        public virtual ThuyenVien? ThuyenTruong { get; set; }

        public int? SoChuyenDiTrongNam { get; set; }

        [MaxLength(255)]
        public string? CangXuatBen { get; set; }

        [MaxLength(255)]
        public string? CangCapBen { get; set; }

        public DateTime? NgayXuatBen { get; set; }

        public DateTime? NgayCapBen { get; set; }

        [Required]
        [MaxLength(50)]
        public string TrangThaiChuyenDi { get; set; } = "Chưa bắt đầu";

        [Column(TypeName = "ntext")]
        public string? GhiChuChuyenDi { get; set; }

        // --- Navigation Properties ---
        // Mối quan hệ M:N với ThuyenVien thông qua bảng ChiTietChuyenDi
        public virtual ICollection<ChiTietChuyenDi> ChiTietChuyenDis { get; set; } = new List<ChiTietChuyenDi>();

        // Mối quan hệ 1:N - Chuyến đi này có nhiều Phiếu thu
        public virtual ICollection<PhieuThu> PhieuThus { get; set; } = new List<PhieuThu>();

        // Mối quan hệ 1:N - Chuyến đi này có nhiều Phiếu chi
        public virtual ICollection<PhieuChi> PhieuChis { get; set; } = new List<PhieuChi>();

        // Mối quan hệ 1:N - Chuyến đi này có nhiều Nhật ký khai thác
        public virtual ICollection<NhatKyKhaiThac> NhatKyKhaiThacs { get; set; } = new List<NhatKyKhaiThac>();

        // --- Thuộc tính Chung (for Sync/Audit) ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}