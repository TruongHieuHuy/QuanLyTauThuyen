using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class VaiTro
    {
        [Key]
        public int IdVaiTro { get; set; }

        [Required]
        [MaxLength(50)]
        public string TenVaiTro { get; set; }

        [MaxLength(250)]
        public string? MoTa { get; set; }

        // Navigation Properties
        public virtual ICollection<VaiTroNguoiDung> VaiTroNguoiDungs { get; set; } = new List<VaiTroNguoiDung>();
    }
}