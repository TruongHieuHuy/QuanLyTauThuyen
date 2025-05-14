using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class HopDongLaoDong
    {
        [Key]
        public int IdHopDong { get; set; }

        [Required]
        public int IdThuyenVien { get; set; }
        [ForeignKey(nameof(IdThuyenVien))]
        public virtual ThuyenVien ThuyenVien { get; set; } = null!;

        [Required]
        public int IdNguoiDung { get; set; }
        [ForeignKey(nameof(IdNguoiDung))]
        public virtual NguoiDung NguoiDung { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string SoHopDong { get; set; } = null!;

        [Required]
        public DateTime NgayKy { get; set; }
        [Required]
        public DateTime NgayHieuLuc { get; set; }
        public DateTime? NgayHetHan { get; set; }

        [MaxLength(100)]
        public string? LoaiHopDong { get; set; }

        [MaxLength(255)]
        public string? AnhHopDong { get; set; }

        [MaxLength(255)]
        public string? GhiChuHopDong { get; set; }

        [Required]
        public DateTime NgayTaoBangGhi { get; set; } = DateTime.Now;
    }
}
