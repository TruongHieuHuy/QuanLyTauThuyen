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
        public string? Mota { get; set; }

        // --- Navigation Properties ---

        // Mối quan hệ M:N với NguoiDung thông qua bảng VaiTroNguoiDung
        public virtual ICollection<VaiTroNguoiDung> VaiTroNguoiDungs { get; set; } = new List<VaiTroNguoiDung>();

        // --- Thuộc tính Chung ---
        // public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}