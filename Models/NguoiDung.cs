using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class NguoiDung
    {
        [Key]
        public int IdNguoiDung { get; set; }

        [Required, MaxLength(50)]
        public string TaiKhoan { get; set; }

        [Required, MaxLength(255)]
        public string MatKhau { get; set; }

        [Required]
        public int IdVaiTro { get; set; }
    }
}