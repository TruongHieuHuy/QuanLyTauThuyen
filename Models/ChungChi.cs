using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChungChi
    {
        [Key]
        public int IdChungChiTV { get; set; }

        public int IdThuyenVien { get; set; }
        [ForeignKey(nameof(IdThuyenVien))]
        public virtual ThuyenVien ThuyenVien { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string TenChungChi { get; set; }

        [MaxLength(50)]
        public string? SoChungChi { get; set; }

        [MaxLength(100)]
        public string? NoiCapChungChi { get; set; }

        public DateTime? NgayCapChungChi { get; set; }
        public DateTime? NgayHetHanChungChi { get; set; }

        public byte[]? HinhAnhScanChungChi { get; set; }
    }
}
