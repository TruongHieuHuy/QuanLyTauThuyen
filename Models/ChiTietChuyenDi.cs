using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Modals
{
    public class ChiTietChuyenDi
    {
        [Key]
        public int IdChiTietChuyenDi { get; set; }

        [Required]
        public int IdChuyenDi { get; set; }

        [Required]
        public int IdThuyenVien { get; set; }

        [MaxLength(100)]
        public string ViTri { get; set; }
    }
}