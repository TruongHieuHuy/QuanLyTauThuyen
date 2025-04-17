using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class VaiTro
    {
        [Key]
        public int IdVaiTro { get; set; }

        [Required, MaxLength(50)]
        public string TenVaiTro { get; set; }

        [MaxLength(255)]
        public string Mota { get; set; }
    }
}