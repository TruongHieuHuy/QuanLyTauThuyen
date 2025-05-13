using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ThuySan
    {
        [Key]
        public int IdThuySan { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenThuySan { get; set; }

        [MaxLength(50)]
        public string? DonViTinh { get; set; }

        [MaxLength(250)]
        public string? MoTaThuySan { get; set; }

        // Navigation
        public virtual ICollection<ChiTietNhatKyKhaiThac> ChiTietNhatKyKhaiThacs { get; set; } = new List<ChiTietNhatKyKhaiThac>();
        public virtual ICollection<ChiTietPhieuThu> ChiTietPhieuThus { get; set; } = new List<ChiTietPhieuThu>();
    }
}