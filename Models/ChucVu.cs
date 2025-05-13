using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChucVu
    {
        [Key]
        public int IdChucVu { get; set; }

        [Required]
        [MaxLength(50)]
        public string TenChucVu { get; set; }

        [MaxLength(250)]
        public string? MoTaChucVu { get; set; }

        // --- Navigation Properties ---

        public virtual ICollection<ThuyenVien> ThuyenViens { get; set; } = new List<ThuyenVien>();

        // --- Thuộc tính Chung ---
        // public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}