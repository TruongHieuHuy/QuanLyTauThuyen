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
        [MaxLength(100)]
        public string TenGiayPhep { get; set; }

        // --- Khóa ngoại liên kết đến Tàu ---
        public int IdTau { get; set; }

        [ForeignKey(nameof(IdTau))]
        public virtual ConTau ConTau { get; set; } = null!;

        [MaxLength(500)]
        public string? MoTa { get; set; }

        public DateTime? NgayCap { get; set; }

        [Required]
        public DateTime NgayHetHan { get; set; }

        public byte[]? HinhAnh { get; set; }
    }
}