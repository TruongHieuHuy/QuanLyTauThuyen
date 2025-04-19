using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    // Bảng 5: NhaThuMua (Buyer)
    public class NhaThuMua
    {
        [Key]
        public int IdNTM { get; set; }

        [Required]
        [MaxLength(150)]
        // Thêm Unique Constraint trong DbContext
        public string TenNTM { get; set; }

        [MaxLength(20)]
        public string? SDT { get; set; }

        [MaxLength(250)]
        public string? DiaChi { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // --- Navigation Properties ---
        public virtual ICollection<PhieuThu> PhieuThus { get; set; } = new List<PhieuThu>();

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}