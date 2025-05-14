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
        [MaxLength(20)]
        public string SoDangKy { get; set; } = null!;

        [Required]
        public int IdNguoiDung_ChuTau { get; set; }
        [ForeignKey(nameof(IdNguoiDung_ChuTau))]
        public virtual NguoiDung ChuTau { get; set; } = null!;

        [MaxLength(255)]
        public string? Nghe { get; set; }

        [MaxLength(50)]
        public string? CongSuatMay { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? ChieuDai { get; set; }

        public int? NamDong { get; set; }

        public DateTime? NgayDangKiem { get; set; }
        public DateTime? NgayHetHanDangKiem { get; set; }

        [Column(TypeName = "varbinary(max)")]
        public byte[]? HinhAnhTau { get; set; }

        [Required]
        [MaxLength(50)]
        public string TrangThaiTau { get; set; } = "Đang hoạt động";

        [MaxLength(255)]
        public string? VungHoatDong { get; set; }

        [MaxLength(255)]
        public string? GhiChuTau { get; set; }

        public string LoaiHinhThuc
        {
            get
            {
                if (ChieuDai >= 16) return "Đánh bắt vùng khơi";
                if (ChieuDai >= 12) return "Đánh bắt vùng lộng";
                return "Đánh bắt gần bờ";
            }
        }

        // Navigation Properties
        public virtual ICollection<ChuyenDi> ChuyenDis { get; set; } = new List<ChuyenDi>();
        public virtual ICollection<GiayPhep> GiayPheps { get; set; } = new List<GiayPhep>();
    }
}