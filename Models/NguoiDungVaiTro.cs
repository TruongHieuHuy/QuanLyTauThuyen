using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyTauThuyen.Models
{
    public class NguoiDungVaiTro
    {
        [Key, Column(Order = 0)]
        public int IdNguoiDung { get; set; }
        [Key, Column(Order = 1)]
        public int IdVaiTro { get; set; }
    }
}