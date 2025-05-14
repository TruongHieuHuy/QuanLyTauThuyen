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
        public string TaiKhoan { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string MatKhau { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        [Column("HoTen")]
        public string HoTen { get; set; } = null!;

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(11)]
        public string? SDT { get; set; }

        [Required]
        public bool TrangThai { get; set; } = true;

        [Required]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<VaiTroNguoiDung> VaiTroNguoiDungs { get; set; } = new List<VaiTroNguoiDung>();
        public virtual ICollection<ConTau> TauChuTau { get; set; } = new List<ConTau>();
        public virtual ICollection<ThuyenVien> ThuyenViens { get; set; } = new List<ThuyenVien>();
        public virtual ThuyenVien? ThuyenVienInfo { get; set; }
        public virtual ICollection<ConTau> TauQuanLy { get; set; } = new List<ConTau>();
        public virtual ICollection<ThuyenVien> ThuyenVienQuanLy { get; set; } = new List<ThuyenVien>();
        public virtual ICollection<HopDongLaoDong> HopDongLaoDongs { get; set; } = new List<HopDongLaoDong>();
    }
}