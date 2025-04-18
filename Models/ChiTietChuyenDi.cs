using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietChuyenDi
    {
        [Key]
        public int IdChiTietChuyenDi { get; set; }
        [Required]
        public int ChuyenDiId { get; set; }
        [Required]
        public int ThuyenVienId { get; set; }
        [MaxLength(255)]
        public string ViTri { get; set; }
    }
}