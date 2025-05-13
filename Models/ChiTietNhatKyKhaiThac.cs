using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietNhatKyKhaiThac
    {
        [Key]
        public int IdChiTietNhatKyKT { get; set; }

        [Required]
        public int IdNhatKyKhaiThac { get; set; }
        [ForeignKey(nameof(IdNhatKyKhaiThac))]
        public virtual NhatKyKhaiThac NhatKyKhaiThac { get; set; } = null!;

        [Required]
        public int IdThuySan { get; set; }
        [ForeignKey(nameof(IdThuySan))]
        public virtual ThuySan ThuySan { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal SoLuongUocTinh { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChuChiTietSanLuong { get; set; }
    }
}
