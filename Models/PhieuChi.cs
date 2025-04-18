using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class PhieuChi
    {
        [Key]
        public int IdPhieuChi { get; set; }
        [Required]
        public int IdNCC { get; set; }
        [Required]
        public int ChuyenDiId { get; set; }
        public DateTime? Ngay { get; set; }
        [MaxLength(50)]
        public string TrangThai { get; set; }
        [Required]
        public int TenantId { get; set; }
    }
}