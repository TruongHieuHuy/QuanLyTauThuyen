using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class ChucVu
    {
        [Key]
        public int IdChucVu { get; set; }

        [Required, MaxLength(100)]
        public string TenChucVu { get; set; }

        [MaxLength(255)]
        public string Mota { get; set; }
    }
}