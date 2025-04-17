using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class ChitietPhieuThu
    {
        [Key]
        public int IdChiTietPhieuThu { get; set; }

        [Required]
        public int IdPhieuThu { get; set; }

        [Required]
        public int IdThuysan { get; set; }

        [Required]
        public decimal SLuong { get; set; }

        [Required]
        public decimal DonGia { get; set; }

        [MaxLength(50)]
        public string TrangThai { get; set; }

        public string GhiChu { get; set; }
    }
}