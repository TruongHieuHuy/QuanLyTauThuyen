using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class ConTau
    {
        [Key]
        public int IdTau { get; set; }

        [Required, MaxLength(50)]
        public string MaSoTau { get; set; }

        [MaxLength(100)]
        public string TenChuTau { get; set; }

        public int? CongSuatMay { get; set; }

        public decimal? ChieuDai { get; set; }

        public DateTime? NgayDangKiem { get; set; }

        [MaxLength(50)]
        public string Trangthai { get; set; }
    }
}