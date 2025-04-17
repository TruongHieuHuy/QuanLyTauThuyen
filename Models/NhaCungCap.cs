using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class NhaCungCap
    {
        [Key]
        public int IdNCC { get; set; }

        [Required, MaxLength(100)]
        public string TenNcc { get; set; }

        [MaxLength(15)]
        public string SDT { get; set; }

        [MaxLength(255)]
        public string Diachi { get; set; }

        public string GhiChu { get; set; }
    }
}