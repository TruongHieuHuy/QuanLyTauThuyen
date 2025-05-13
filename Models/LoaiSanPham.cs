using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class LoaiSanPham
    {
        [Key]
        public int IdLoaiSanPham { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenLoaiSanPham { get; set; }

        // Navigation
        public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}
