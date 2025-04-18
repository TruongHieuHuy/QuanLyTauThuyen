using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class NguoiDung
    {
        [Key]
        public int IdNguoiDung { get; set; }
        [Required]
        [MaxLength(100)]
        public string TaiKhoan { get; set; }
        [Required]
        [MaxLength(200)]
        public string MatKhau { get; set; }
        [MaxLength(100)]
        public string TenNguoiDung { get; set; }
        [MaxLength(20)]
        public string CCCD { get; set; }
        [MaxLength(20)]
        public string SDT { get; set; }
        [MaxLength(255)]
        public string DiaChi { get; set; }
        [MaxLength(255)]
        public string HinhAnh { get; set; }
    }
}