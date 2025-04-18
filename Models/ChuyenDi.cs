using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class ChuyenDi
    {
        [Key]
        public int IdChuyenDi { get; set; }
        public DateTime? NgayDi { get; set; }
        public DateTime? NgayVe { get; set; }
        [MaxLength(50)]
        public string TrangThai { get; set; }
        [Required]
        public int IdGiayPhep { get; set; }
        [Required]
        public int TauId { get; set; }
        [Required]
        public int TenantId { get; set; }
    }
}