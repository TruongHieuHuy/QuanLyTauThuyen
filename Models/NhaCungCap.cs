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
        [MaxLength(150)]
        // Thêm Unique Constraint trong DbContext
        public string TenNCC { get; set; }

        [MaxLength(20)]
        public string? SDT { get; set; }

        [MaxLength(250)]
        public string? DiaChi { get; set; } // Đã chuẩn hóa

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // --- Navigation Properties ---

        // Mối quan hệ 1:N - Nhà cung cấp này xuất hiện trong nhiều Phiếu chi
        public virtual ICollection<PhieuChi> PhieuChis { get; set; } = new List<PhieuChi>();

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}