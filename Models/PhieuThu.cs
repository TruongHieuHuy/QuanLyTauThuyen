using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class PhieuThu
    {
        [Key]
        public int IdPhieuThu { get; set; }
        [Required]
        public int IdNTM { get; set; }
        [Required]
        public int ChuyenDiId { get; set; }
        public DateTime? Ngay { get; set; }
        [MaxLength(50)]
        public string TrangThai { get; set; }
        [Required]
        public int TenantId { get; set; }
    }
}