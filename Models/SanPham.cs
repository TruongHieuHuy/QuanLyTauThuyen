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
        [MaxLength(200)]
        public string TenSanPham { get; set; } = null!;

        [MaxLength(100)]
        public string? LoaiSanPham { get; set; }

        [Required]
        [MaxLength(50)]
        public string DonViTinhSP { get; set; } = null!;

        [Column(TypeName = "ntext")]
        public string? MoTaSanPham { get; set; }

        // Navigation Properties
        public virtual ICollection<ChiTietPhieuChi> ChiTietPhieuChis { get; set; } = new List<ChiTietPhieuChi>();
    }
}