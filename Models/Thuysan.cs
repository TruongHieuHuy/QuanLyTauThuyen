using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class Thuysan
    {
        [Key]
        public int IdThuysan { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenThuysan { get; set; } // Đã chuẩn hóa

        [MaxLength(250)]
        public string? Mota { get; set; }

        // --- Navigation Properties ---

        // Mối quan hệ 1:N - Loại thủy sản này xuất hiện trong nhiều Chi tiết phiếu thu
        public virtual ICollection<ChiTietPhieuThu> ChiTietPhieuThus { get; set; } = new List<ChiTietPhieuThu>();

        // --- Thuộc tính Chung ---
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}