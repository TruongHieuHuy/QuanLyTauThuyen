using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class GiayPhep
    {
        [Key]
        public int IdGiayPhep { get; set; }

        [Required]
        public int IdTau { get; set; }
        [ForeignKey(nameof(IdTau))]
        public virtual ConTau ConTau { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string TenGiayPhep { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string SoGiayPhep { get; set; } = null!;

        [MaxLength(255)]
        public string? NoiCap { get; set; }

        [Required]
        public DateTime NgayCap { get; set; }
        public DateTime? NgayHetHan { get; set; }

        [Column(TypeName = "varbinary(max)")]
        public byte[]? HinhAnh { get; set; }

        [Column(TypeName = "ntext")]
        public string? MoTaGiayPhep { get; set; }
    }
}