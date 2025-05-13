using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietPhieuChi
    {
        [Key]
        public int IdChiTietPhieuChi { get; set; }

        [Required]
        public int IdPhieuChi { get; set; }
        [ForeignKey(nameof(IdPhieuChi))]
        public virtual PhieuChi PhieuChi { get; set; } = null!;

        public int? IdSanPham { get; set; }
        [ForeignKey(nameof(IdSanPham))]
        public virtual SanPham? SanPham { get; set; }

        [Required]
        [MaxLength(255)]
        public string TenHangMucChi { get; set; } = null!;

        [Column(TypeName = "decimal(10,2)")]
        public decimal? SoLuongMua { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGiaMua { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ThanhTienChi { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChuChiTietChi { get; set; }
    }
}