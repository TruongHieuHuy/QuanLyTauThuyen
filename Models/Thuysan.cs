using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class Thuysan
    {
        [Key]
        public int IdThuysan { get; set; }
        [Required]
        [MaxLength(100)]
        public string TenThuysan { get; set; }
        [MaxLength(255)]
        public string HinhAnh { get; set; }
        [MaxLength(500)]
        public string MoTa { get; set; }
    }
}