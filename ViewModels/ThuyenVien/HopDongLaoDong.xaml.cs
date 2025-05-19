using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using QuanLyTauThuyen.Data;
using TVModel = QuanLyTauThuyen.Models.ThuyenVien;

namespace QuanLyTauThuyen.ViewModels.ThuyenVien
{
    /// <summary>
    /// Interaction logic for HopDongLaoDong.xaml
    /// </summary>
    public partial class HopDongLaoDong : Page
    {
        private readonly ContextTauCaDb _dbContext;
        public HopDongLaoDong()
        {
            InitializeComponent();
            _dbContext = App.DbContext;
        }

        private void BtnAddThuyenVien_Click(object sender, RoutedEventArgs e)
        {
            string hoTen = this.FindName("txtHoTen") is TextBox txtHoTen ? txtHoTen.Text.Trim() : string.Empty;
            string cccd = this.FindName("txtCCCD") is TextBox txtCCCD ? txtCCCD.Text.Trim() : string.Empty;
            DateTime? ngaySinh = this.FindName("dpNgaySinh") is DatePicker dpNgaySinh ? dpNgaySinh.SelectedDate : null;
            string sdt = this.FindName("txtSDT") is TextBox txtSDT ? txtSDT.Text.Trim() : string.Empty;
            string diaChi = this.FindName("txtDiaChi") is TextBox txtDiaChi ? txtDiaChi.Text.Trim() : string.Empty;

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên thuyền viên.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Có thể kiểm tra thêm các trường khác nếu cần

            var thuyenVien = new TVModel
            {
                HoTenThuyenVien = hoTen,
                CCCD = cccd,
                NgaySinh = ngaySinh,
                SDT = sdt,
                DiaChi = diaChi,
                IdChucVu = 1 // Giả sử 1 là mặc định, nên thay bằng chọn từ UI
            };

            _dbContext.ThuyenViens.Add(thuyenVien);
            _dbContext.SaveChanges();

            MessageBox.Show("Thêm thuyền viên thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            // Xóa input
            if (this.FindName("txtHoTen") is TextBox txtHoTenClear) txtHoTenClear.Text = "";
            if (this.FindName("txtCCCD") is TextBox txtCCCDClear) txtCCCDClear.Text = "";
            if (this.FindName("dpNgaySinh") is DatePicker dpNgaySinhClear) dpNgaySinhClear.SelectedDate = null;
            if (this.FindName("txtSDT") is TextBox txtSDTClear) txtSDTClear.Text = "";
            if (this.FindName("txtDiaChi") is TextBox txtDiaChiClear) txtDiaChiClear.Text = "";
        }
    }
}
