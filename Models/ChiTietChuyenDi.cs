using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietChuyenDi
    {
        [Key]
        public int IdChiTietChuyenDi { get; set; }

        // Khóa tự nhiên là (IdChuyenDi, IdThuyenvien) - Cần Unique Constraint trong DbContext
        public int IdChuyenDi { get; set; }

        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi ChuyenDi { get; set; } = null!;

        public int IdThuyenvien { get; set; }

        [ForeignKey(nameof(IdThuyenvien))]
        public virtual ThuyenVien ThuyenVien { get; set; } = null!;

        [MaxLength(100)]
        public string? ViTri { get; set; }

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}