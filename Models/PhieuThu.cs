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

        public int IdChuyenDi { get; set; }
        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi ChuyenDi { get; set; } = null!;

        public int? IdNTM { get; set; }
        [ForeignKey(nameof(IdNTM))]
        public virtual NhaThuMua? NhaThuMua { get; set; }

        public DateTime? NgayLapPhieuThu { get; set; }

        [MaxLength(50)]
        public string? SoHoaDonThu { get; set; }

        public decimal? TongTienThu { get; set; }

        [MaxLength(50)]
        public string? HinhThucThanhToanThu { get; set; }

        [MaxLength(50)]
        public string? TrangThaiPhieuThu { get; set; }

        [MaxLength(500)]
        public string? GhiChuPhieuThu { get; set; }

        // Navigation
        public virtual ICollection<ChiTietPhieuThu> ChiTietPhieuThus { get; set; } = new List<ChiTietPhieuThu>();
    }
}