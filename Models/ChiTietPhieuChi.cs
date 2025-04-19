using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietPhieuChi
    {
        [Key]
        public int IdChiTietPhieuChi { get; set; }

        // --- Khóa ngoại liên kết đến Phiếu chi ---
        public int IdPhieuChi { get; set; }
        [ForeignKey(nameof(IdPhieuChi))]
        public virtual PhieuChi PhieuChi { get; set; } = null!; // Navigation Property tới Phiếu chi

        // --- Khóa ngoại liên kết đến Sản phẩm ---
        public int IdSanPham { get; set; }
        [ForeignKey(nameof(IdSanPham))]
        public virtual SanPham SanPham { get; set; } = null!; // Navigation Property tới Sản phẩm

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