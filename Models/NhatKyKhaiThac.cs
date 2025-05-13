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

        [Required]
        public int IdChuyenDi { get; set; }
        [ForeignKey(nameof(IdChuyenDi))]
        public virtual ChuyenDi ChuyenDi { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string MaSoTauGhiNhan { get; set; } = null!;

        [Required]
        public DateTime ThoiGianBatDauKT { get; set; }
        [Required]
        public DateTime ThoiGianKetThucKT { get; set; }

        [MaxLength(50)]
        public string? KinhDo { get; set; }
        [MaxLength(50)]
        public string? ViDo { get; set; }

        [Column(TypeName = "ntext")]
        public string? MoTaViTriKhaiThac { get; set; }

        [MaxLength(255)]
        public string? NguCu { get; set; }
        public int? SoLuongNguCuSuDung { get; set; }
        [MaxLength(50)]
        public string? DoSauNguCu { get; set; }
        [MaxLength(50)]
        public string? DoDaiNguCu { get; set; }

        [Column(TypeName = "ntext")]
        public string? GhiChu { get; set; }

        public int? IdNguoiGhiNhatKy { get; set; }
        [ForeignKey(nameof(IdNguoiGhiNhatKy))]
        public virtual NguoiDung? NguoiGhiNhatKy { get; set; }

        [Column(TypeName = "ntext")]
        public string? DieuKienThoiTiet { get; set; }

        [Required]
        public DateTime NgayGioGhiNhatKy { get; set; } = DateTime.Now;

        // Navigation
        public virtual ICollection<ChiTietNhatKyKhaiThac> ChiTietNhatKyKhaiThacs { get; set; } = new List<ChiTietNhatKyKhaiThac>();
    }
}
