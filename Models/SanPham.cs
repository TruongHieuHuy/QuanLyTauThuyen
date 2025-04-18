using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class SanPham
    {
        [Key]
        public int IdSanPham { get; set; }
        [Required]
        [MaxLength(100)]
        public string TenSanPham { get; set; }
        [MaxLength(500)]
        public string MoTa { get; set; }
    }
}