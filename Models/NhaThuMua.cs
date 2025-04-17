using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class NhaThuMua
    {
        [Key]
        public int IdNTM { get; set; }

        [Required, MaxLength(100)]
        public string TenNTM { get; set; }

        [MaxLength(15)]
        public string SDT { get; set; }

        [MaxLength(255)]
        public string Diachi { get; set; }

        public string GhiChu { get; set; }
    }
}