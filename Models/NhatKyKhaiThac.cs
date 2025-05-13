using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class NhatKyKhaiThac
    {
        [Key]
        public int IdNhatKyKhaiThac { get; set; }

        public int IdChuyenDi { get; set; }
        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi ChuyenDi { get; set; } = null!;

        [MaxLength(50)]
        public string? MaSoTauGhiNhan { get; set; }

        public DateTime? ThoiGianBatDauKT { get; set; }
        public DateTime? ThoiGianKetThucKT { get; set; }

        [MaxLength(50)]
        public string? KinhDo { get; set; }
        [MaxLength(50)]
        public string? ViDo { get; set; }

        [MaxLength(250)]
        public string? MoTaViTriKhaiThac { get; set; }

        [MaxLength(100)]
        public string? NguCu { get; set; }
        [MaxLength(50)]
        public string? DoSauNguCu { get; set; }
        [MaxLength(50)]
        public string? DoDaiNguCu { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        public int? IdNguoiGhiNhatKy { get; set; }
        [ForeignKey(nameof(IdNguoiGhiNhatKy))]
        public virtual NguoiDung? NguoiGhiNhatKy { get; set; }

        [MaxLength(250)]
        public string? DieuKienThoiTiet { get; set; }

        public DateTime? NgayGioGhiNhatKy { get; set; }

        // Navigation
        public virtual ICollection<ChiTietNhatKyKhaiThac> ChiTietNhatKyKhaiThacs { get; set; } = new List<ChiTietNhatKyKhaiThac>();
    }
}
