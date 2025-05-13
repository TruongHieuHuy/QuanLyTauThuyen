using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietNhatKyKhaiThac
    {
        [Key]
        public int IdChiTietNhatKyKT { get; set; }

        public int IdNhatKyKhaiThac { get; set; }
        [ForeignKey(nameof(IdNhatKyKhaiThac))]
        public virtual NhatKyKhaiThac NhatKyKhaiThac { get; set; } = null!;

        public int IdThuySan { get; set; }
        [ForeignKey(nameof(IdThuySan))]
        public virtual ThuySan ThuySan { get; set; } = null!;

        public decimal? SoLuongUocTinh { get; set; }

        [MaxLength(500)]
        public string? GhiChuChiTietSanLuong { get; set; }
    }
}
