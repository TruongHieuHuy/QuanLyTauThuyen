using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class SanPham
    {
        [Key]
        public int IdSanPham { get; set; }

        [Required]
        [MaxLength(100)]
        // Thêm Unique Constraint trong DbContext
        public string TenSanPham { get; set; }

        [MaxLength(250)]
        public string? Mota { get; set; }

        [Required]
        public int IdLoaiSanPham { get; set; }
        [ForeignKey(nameof(IdLoaiSanPham))]
        public virtual LoaiSanPham LoaiSanPham { get; set; } = null!;

        [MaxLength(50)]
        public string? DonViTinhSP { get; set; }

        // --- Navigation Properties ---

        // Mối quan hệ 1:N - Sản phẩm này xuất hiện trong nhiều Chi tiết phiếu chi
        public virtual ICollection<ChiTietPhieuChi> ChiTietPhieuChis { get; set; } = new List<ChiTietPhieuChi>();

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}