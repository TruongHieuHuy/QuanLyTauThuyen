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
        [MaxLength(100)]
        public string TenChucVu { get; set; } = null!;

        [Column(TypeName = "ntext")]
        public string? MoTaChucVu { get; set; }

        // --- Navigation Properties ---

        public virtual ICollection<ThuyenVien> ThuyenViens { get; set; } = new List<ThuyenVien>();
    }
}