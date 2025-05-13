using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class NguoiDung
    {
        [Key]
        public int IdNguoiDung { get; set; }

        [Required]
        [MaxLength(100)]
        public string TaiKhoan { get; set; }

        [Required]
        public string MatKhau { get; set; }

        [Required]
        [MaxLength(150)]
        public string HoTen { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? SDT { get; set; }

        [MaxLength(50)]
        public string? TrangThai { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<VaiTroNguoiDung> VaiTroNguoiDungs { get; set; } = new List<VaiTroNguoiDung>();
        public virtual ICollection<ConTau> TauChuTau { get; set; } = new List<ConTau>();
        public virtual ICollection<ThuyenVien> ThuyenViens { get; set; } = new List<ThuyenVien>();
        public virtual ICollection<PhanQuyenThuyenVien> QuyenDaCap { get; set; } = new List<PhanQuyenThuyenVien>();
        public virtual ThuyenVien? ThuyenVienInfo { get; set; }
        public virtual ICollection<ConTau> TauQuanLy { get; set; } = new List<ConTau>();
        public virtual ICollection<ThuyenVien> ThuyenVienQuanLy { get; set; } = new List<ThuyenVien>();
    }
}