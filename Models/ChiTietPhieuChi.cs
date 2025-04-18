using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietPhieuChi
    {
        [Key]
        public int IdChiTietPhieuChi { get; set; }
        [Required]
        public int PhieuChiId { get; set; }
        [MaxLength(100)]
        public string TenSp { get; set; }
        public decimal? SoLuong { get; set; }
        public decimal? DonGia { get; set; }
        [MaxLength(500)]
        public string GhiChu { get; set; }
    }
}