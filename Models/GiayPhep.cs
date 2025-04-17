using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class GiayPhep
    {
        [Key]
        public int IdGiayPhep { get; set; }

        [Required, MaxLength(100)]
        public string TenGiayPhep { get; set; }

        [Required]
        public int IdTau { get; set; }

        public string MoTa { get; set; }

        public DateTime? NgayCap { get; set; }

        public DateTime? Ngayhethan { get; set; }

        [MaxLength(255)]
        public string DuongDanHinhAnh { get; set; }
    }
}