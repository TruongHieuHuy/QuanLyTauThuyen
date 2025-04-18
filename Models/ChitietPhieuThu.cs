using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietPhieuThu
    {
        [Key]
        public int IdChiTietPhieuThu { get; set; }
        [Required]
        public int PhieuThuId { get; set; }
        [Required]
        public int ThuysanId { get; set; }
        public decimal? SoLuong { get; set; }
        public decimal? DonGia { get; set; }
        [MaxLength(500)]
        public string GhiChu { get; set; }
    }
}