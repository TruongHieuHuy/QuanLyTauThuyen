using QuanLyTauThuyen.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class ThuyenVien
    {
        [Key]
        public int IdThuyenVien { get; set; }

        [Required]
        [MaxLength(150)]
        public string HoTenThuyenVien { get; set; } = null!;

        [Required]
        public int IdChucVu { get; set; }
        [ForeignKey(nameof(IdChucVu))]
        public virtual ChucVu ChucVu { get; set; } = null!;

        [MaxLength(20)]
        public string? CCCD { get; set; } // Unique if not null

        public DateTime? NgaySinh { get; set; }

        [MaxLength(15)]
        public string? SDT { get; set; }

        [MaxLength(255)]
        public string? DiaChi { get; set; }

        [Column(TypeName = "varbinary(max)")]
        public byte[]? HinhAnhThuyenVien { get; set; }

        public int? IdNguoiDung_ThuyenVien { get; set; } 
        [ForeignKey(nameof(IdNguoiDung_ThuyenVien))]
        public virtual NguoiDung? TaiKhoanNguoiDung { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChuThuyenVien { get; set; }

        // Navigation Properties
        public virtual ICollection<ChiTietChuyenDi> ChiTietChuyenDis { get; set; } = new List<ChiTietChuyenDi>();

        // Add missing navigation property for ChungChi
        public virtual ICollection<ChungChi> ChungChis { get; set; } = new List<ChungChi>();

        public virtual ICollection<HopDongLaoDong> HopDongLaoDongs { get; set; } = new List<HopDongLaoDong>();
    }
}