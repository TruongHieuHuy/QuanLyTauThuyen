using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class VaiTroNguoiDung
    {
        // Khóa kết hợp (Composite Key) - Cần cấu hình trong DbContext
        [Key]
        public int IdNguoiDung { get; set; }
        [Key]
        public int IdVaiTro { get; set; }

        // --- Navigation Properties ---

        [ForeignKey(nameof(IdNguoiDung))] 
        public virtual NguoiDung NguoiDung { get; set; } = null!; 

        [ForeignKey(nameof(IdVaiTro))] 
        public virtual VaiTro VaiTro { get; set; } = null!;

        // --- Thuộc tính Chung ---
        // Có thể thêm các thuộc tính riêng cho mối quan hệ này nếu cần (ví dụ: ngày bắt đầu/kết thúc vai trò)
        // public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // public DateTime LastModifiedAt { get; set; } = DateTime.UtcNow;
        // public byte[]? RowVersion { get; set; }
    }
}