using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class PhanLoai
    {
        [Key]
        public int IdPhanLoai { get; set; }

        [Required, MaxLength(100)]
        public string TenPhanLoai { get; set; }

        [MaxLength(255)]
        public string Mota { get; set; }
    }
}