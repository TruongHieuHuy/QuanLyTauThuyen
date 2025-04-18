using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class GiayPhep
    {
        [Key]
        public int IdGiayPhep { get; set; }
        [Required]
        [MaxLength(100)]
        public string TenGiayPhep { get; set; }
        [MaxLength(255)]
        public string MoTa { get; set; }
        public DateTime? NgayCap { get; set; }
        public DateTime? NgayHetHan { get; set; }
        [MaxLength(255)]
        public string HinhAnh { get; set; }
        [Required]
        public int TauId { get; set; }
    }
}