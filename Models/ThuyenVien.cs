using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class ThuyenVien
    {
        [Key]
        public int IdThuyenVien { get; set; }

        [Required, MaxLength(10)]
        public string MaThuyenVien { get; set; }

        [Required, MaxLength(100)]
        public string TenThuyenVien { get; set; }

        public int? IdChucVu { get; set; }

        [Required, MaxLength(12)]
        public string CCCD { get; set; }

        [MaxLength(15)]
        public string SDT { get; set; }

        [MaxLength(255)]
        public string DiaChi { get; set; }

        [MaxLength(255)]
        public string DuongDanHinhAnh { get; set; }
    }
}