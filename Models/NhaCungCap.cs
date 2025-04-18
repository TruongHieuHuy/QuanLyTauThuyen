using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class NhaCungCap
    {
        [Key]
        public int IdNCC { get; set; }
        [Required]
        [MaxLength(100)]
        public string TenNCC { get; set; }
        [MaxLength(20)]
        public string SDT { get; set; }
        [MaxLength(255)]
        public string DiaChi { get; set; }
        [MaxLength(500)]
        public string GhiChu { get; set; }
        [Required]
        public int TenantId { get; set; }
    }
}