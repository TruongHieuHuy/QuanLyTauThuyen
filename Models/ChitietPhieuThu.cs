using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietPhieuThu
    {
        [Key]
        public int IdChiTietPhieuThu { get; set; }

        [Required]
        public int IdPhieuThu { get; set; }
        [ForeignKey(nameof(IdPhieuThu))]
        public virtual PhieuThu PhieuThu { get; set; } = null!;

        [Required]
        public int IdThuySan { get; set; }
        [ForeignKey(nameof(IdThuySan))]
        public virtual ThuySan ThuySan { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SoLuongBan { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGiaBan { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ThanhTienThu { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChuChiTietThu { get; set; }
    }
}