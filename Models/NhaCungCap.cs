using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    // Bảng 8: NhaCungCap (Supplier)
    public class NhaCungCap
    {
        [Key]
        public int IdNCC { get; set; }

        [Required]
        [MaxLength(200)]
        public string TenNCC { get; set; } = null!;

        [MaxLength(15)]
        public string? SDTNCC { get; set; }

        [MaxLength(255)]
        public string? DiaChiNCC { get; set; }

        [MaxLength(150)]
        public string? EmailNCC { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChuNCC { get; set; }

        // Navigation Properties
        public virtual ICollection<PhieuChi> PhieuChis { get; set; } = new List<PhieuChi>();

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}