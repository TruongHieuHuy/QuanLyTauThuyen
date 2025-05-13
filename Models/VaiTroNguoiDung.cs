using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class VaiTroNguoiDung
    {
        [Key, Column(Order = 0)]
        public int IdNguoiDung { get; set; }
        [Key, Column(Order = 1)]
        public int IdVaiTro { get; set; }

        [Required]
        public DateTime NgayGan { get; set; } = DateTime.Now;

        [ForeignKey(nameof(IdNguoiDung))]
        public virtual NguoiDung NguoiDung { get; set; } = null!;

        [ForeignKey(nameof(IdVaiTro))]
        public virtual VaiTro VaiTro { get; set; } = null!;
    }
}