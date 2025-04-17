using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class ChuyenDi
    {
        [Key]
        public int IdChuyenDi { get; set; }

        public DateTime? NgayDi { get; set; }

        public DateTime? NgayVe { get; set; }

        [MaxLength(50)]
        public string TrangThai { get; set; }

        public int? IdGiayPhep { get; set; }

        [Required]
        public int IdTau { get; set; }
    }
}