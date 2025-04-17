using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class PhieuChi
    {
        [Key]
        public int IdPhieuChi { get; set; }

        public int? IdNCC { get; set; }

        public int? IdChuyenDi { get; set; }

        public int? IdPhanLoai { get; set; }

        [Required]
        public DateTime Ngay { get; set; }
    }
}