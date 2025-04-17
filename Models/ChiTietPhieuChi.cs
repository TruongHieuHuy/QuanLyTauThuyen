using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class ChiTietPhieuChi
    {
        [Key]
        public int IdChiTietPhieuChi { get; set; }

        [Required]
        public int IdPhieuChi { get; set; }

        [Required, MaxLength(100)]
        public string TenSp { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        public decimal DonGia { get; set; }

        [MaxLength(50)]
        public string TrangThai { get; set; }

        public string GhiChu { get; set; }
    }
}