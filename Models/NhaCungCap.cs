using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    // Bảng 8: NhaCungCap (Supplier)
    public class NhaCungCap
    {

        // Khóa ngoại liên kết đến người dùng
        public int IdNguoiDung { get; set; } // Changed from nullable to non-nullable for consistency with usage

        // Khóa chính
        [Key]
        public int IdNCC { get; set; }

        [Required]
        [MaxLength(200)]
        public string TenNCC { get; set; }

        [MaxLength(15)]
        public string? SDTNCC { get; set; }

        [MaxLength(255)]
        public string? DiaChiNCC { get; set; }

        [MaxLength(150)]
        public string? EmailNCC { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChuNCC { get; set; }

        // Navigation Properties

        // Mối quan hệ 1:N - Nhà cung cấp này có nhiều phiếu chi    
        public virtual ICollection<PhieuChi> PhieuChis { get; set; } = new List<PhieuChi>();
    }
}