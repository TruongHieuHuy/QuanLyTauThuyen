using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ConTau
    {
        [Key]
        public int IdTau { get; set; }

        [Required]
        [MaxLength(50)]
        public string SoDangKy { get; set; } // Changed from MaSoTau

        public int IdNguoiDung_ChuTau { get; set; }
        [ForeignKey(nameof(IdNguoiDung_ChuTau))]
        public virtual NguoiDung ChuTau { get; set; } = null!;

        [MaxLength(100)]
        public string? Nghe { get; set; }

        [MaxLength(50)]
        public string? CongSuatMay { get; set; }

        public decimal? ChieuDai { get; set; }

        public int? NamDong { get; set; }

        public DateTime? NgayDangKiem { get; set; }
        public DateTime? NgayHetHanDangKiem { get; set; }

        public byte[]? HinhAnhTau { get; set; }

        [MaxLength(50)]
        public string? TrangThaiTau { get; set; }

        [MaxLength(100)]
        public string? VungHoatDong { get; set; }

        [MaxLength(500)]
        public string? GhiChuTau { get; set; }

        // Navigation Properties
        public virtual ICollection<ChuyenDi> ChuyenDis { get; set; } = new List<ChuyenDi>();
        public virtual ICollection<GiayPhep> GiayPheps { get; set; } = new List<GiayPhep>();

        // Navigation cho quản lý tàu
        public virtual NguoiDung? NguoiDungQuanLy { get; set; }
    }
}