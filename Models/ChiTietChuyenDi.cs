using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ChiTietChuyenDi
    {
        [Key]
        public int IdChiTietChuyenDi { get; set; }

        [Required]
        public int IdChuyenDi { get; set; }

        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi ChuyenDi { get; set; } = null!;

        [Required]
        public int IdThuyenVien { get; set; }

        [ForeignKey(nameof(IdThuyenVien))]
        public virtual ThuyenVien ThuyenVien { get; set; } = null!;

        [MaxLength(100)]
        public string? VaiTroTrongChuyen { get; set; }
    }
}