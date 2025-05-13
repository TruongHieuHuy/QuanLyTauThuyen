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
        public string? SDTNTM { get; set; }

        [MaxLength(250)]
        public string? DiaChiNTM { get; set; }

        [MaxLength(100)]
        public string? EmailNTM { get; set; }

        [MaxLength(500)]
        public string? GhiChuNTM { get; set; }

        // --- Navigation Properties ---
        public virtual ICollection<PhieuThu> PhieuThus { get; set; } = new List<PhieuThu>();
    }
}