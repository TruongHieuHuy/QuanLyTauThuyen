using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class PhieuThu
    {
        [Key]
        public int IdPhieuThu { get; set; }

        [Required]
        public int IdChuyenDi { get; set; }
        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi ChuyenDi { get; set; } = null!;

        public int? IdNTM { get; set; }
        [ForeignKey(nameof(IdNTM))]
        public virtual NhaThuMua? NhaThuMua { get; set; }

        [Required]
        public DateTime NgayLapPhieuThu { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? SoHoaDonThu { get; set; } // Unique if not null

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTienThu { get; set; } = 0;

        [MaxLength(100)]
        public string? HinhThucThanhToanThu { get; set; }

        [Required]
        [MaxLength(50)]
        public string TrangThaiPhieuThu { get; set; } = "Chưa thanh toán";

        [Column(TypeName = "ntext")]
        public string? GhiChuPhieuThu { get; set; }

        // Navigation
        public virtual ICollection<ChiTietPhieuThu> ChiTietPhieuThus { get; set; } = new List<ChiTietPhieuThu>();
    }
}