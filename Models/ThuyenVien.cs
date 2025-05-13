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
        public string HoTenThuyenVien { get; set; }

        public int IdChucVu { get; set; }
        [ForeignKey(nameof(IdChucVu))]
        public virtual ChucVu ChucVu { get; set; } = null!;

        [MaxLength(20)]
        public string? CCCD { get; set; }

        public DateTime? NgaySinh { get; set; }

        [MaxLength(20)]
        public string? SDT { get; set; }

        [MaxLength(250)]
        public string? DiaChi { get; set; }

        public byte[]? HinhAnhThuyenVien { get; set; }

        public int? IdNguoiDung_ThuyenVien { get; set; }
        [ForeignKey(nameof(IdNguoiDung_ThuyenVien))]
        public virtual NguoiDung? TaiKhoanNguoiDung { get; set; }

        [MaxLength(500)]
        public string? GhiChuThuyenVien { get; set; }

        // Navigation Properties
        public virtual ICollection<ChiTietChuyenDi> ChiTietChuyenDis { get; set; } = new List<ChiTietChuyenDi>();
        public virtual ICollection<PhanQuyenThuyenVien> QuyenDuocCap { get; set; } = new List<PhanQuyenThuyenVien>();
    }
}