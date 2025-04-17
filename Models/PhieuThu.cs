using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class PhieuThu
    {
        [Key]
        public int IdPhieuThu { get; set; }

        [Required]
        public int IdNTM { get; set; }

        [Required]
        public int IdChuyenDi { get; set; }

        public int? IdPhanLoai { get; set; }

        [Required]
        public DateTime Ngay { get; set; }
    }
}