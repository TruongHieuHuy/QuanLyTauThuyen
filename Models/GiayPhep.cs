using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class GiayPhep
    {
        [Key]
        public int IdGiayPhep { get; set; }

        public int IdTau { get; set; }
        [ForeignKey(nameof(IdTau))]
        public virtual ConTau ConTau { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string TenGiayPhep { get; set; }

        [MaxLength(50)]
        public string? SoGiayPhep { get; set; }

        [MaxLength(100)]
        public string? NoiCap { get; set; }

        public DateTime? NgayCap { get; set; }
        public DateTime? NgayHetHan { get; set; }

        public byte[]? HinhAnh { get; set; }

        [MaxLength(500)]
        public string? MoTaGiayPhep { get; set; }
    }
}