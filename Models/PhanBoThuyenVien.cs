using System.ComponentModel.DataAnnotations;

namespace QuanLyTauThuyen.Models
{
    public class PhanBoThuyenVien
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int TauId { get; set; }
        [Required]
        public int ThuyenVienId { get; set; }
    }
}