using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class Tau
    {
        [Key]
        public int IdTau { get; set; }
        [Required]
        [MaxLength(50)]
        public string MaSoTau { get; set; }
        public decimal? CongSuatMay { get; set; }
        public decimal? ChieuDai { get; set; }
        public DateTime? NgayDangKiem { get; set; }
        [MaxLength(50)]
        public string TrangThai { get; set; }
        [Required]
        public int TenantId { get; set; }
    }
}