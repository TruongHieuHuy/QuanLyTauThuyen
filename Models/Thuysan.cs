using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class Thuysan
    {
        [Key]
        public int IdThuysan { get; set; }

        [Required, MaxLength(100)]
        public string Tenthuysan { get; set; }

        [MaxLength(255)]
        public string DuongDanHinhAnh { get; set; }

        [MaxLength(255)]
        public string Mota { get; set; }
    }
}