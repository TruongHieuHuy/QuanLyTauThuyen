using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChungChi
    {
        [Key]
        public int IdChungChiTV { get; set; }

        [Required]
        public int IdThuyenVien { get; set; }
        [ForeignKey(nameof(IdThuyenVien))]
        public virtual ThuyenVien ThuyenVien { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string TenChungChi { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string SoChungChi { get; set; } = null!;

        [MaxLength(255)]
        public string? NoiCapChungChi { get; set; }

        [Required]
        public DateTime NgayCapChungChi { get; set; }
        public DateTime? NgayHetHanChungChi { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string? HinhAnhScanChungChi { get; set; }
    }
}
