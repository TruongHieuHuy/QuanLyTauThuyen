using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietPhieuThu
    {
        [Key]
        public int IdChiTietPhieuThu { get; set; }

        // --- Khóa ngoại liên kết đến Phiếu thu ---
        public int IdPhieuThu { get; set; }
        [ForeignKey(nameof(IdPhieuThu))]
        public virtual PhieuThu PhieuThu { get; set; } = null!; // Navigation Property tới Phiếu thu

        // --- Khóa ngoại liên kết đến Thủy sản ---
        public int IdThuysan { get; set; }
        [ForeignKey(nameof(IdThuysan))]
        public virtual Thuysan Thuysan { get; set; } = null!; // Navigation Property tới Thủy sản

        [Required]
        public decimal SoLuong { get; set; }

        [Required]
        public decimal DonGia { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}