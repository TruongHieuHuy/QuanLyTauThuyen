using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    // Bảng 5: NhaThuMua (Buyer)
    public class NhaThuMua
    {
        public int IdNguoiDung { get; set; }

        [Key]
        public int IdNTM { get; set; }

        [Required]
        [MaxLength(200)]
        public string TenNTM { get; set; } = null!;

        [MaxLength(15)]
        public string? SDTNTM { get; set; }

        [MaxLength(255)]
        public string? DiaChiNTM { get; set; }

        [MaxLength(150)]
        public string? EmailNTM { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChuNTM { get; set; }

        public virtual ICollection<PhieuThu> PhieuThus { get; set; } = new List<PhieuThu>();
    }
}