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

namespace QuanLyTauThuyen.Views.ConTau
{
    /// <summary>
    /// Interaction logic for DanhSachGiayPhep.xaml
    /// </summary>
    public partial class DanhSachGiayPhep : Window
    {
        public DanhSachGiayPhep(int idTau)
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            // Mở cửa sổ thêm giấy phép
            var addGiayPhepWindow = new ChiTietGiayPhep();
            addGiayPhepWindow.ShowDialog();
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            // Xóa giấy phép đã chọn
            var selectedGiayPhep = (sender as Button)?.DataContext;
            if (selectedGiayPhep != null)
            {
                // Xóa giấy phép từ danh sách
                // ...
            }
        }

        private void btnCapNhat_Click(object sender, RoutedEventArgs e)
        {
            // Cập nhật giấy phép đã chọn
            var selectedGiayPhep = (sender as Button)?.DataContext;
            if (selectedGiayPhep != null)
            {
                // Mở cửa sổ cập nhật giấy phép
                var updateGiayPhepWindow = new ChiTietGiayPhep();
                updateGiayPhepWindow.ShowDialog();
            }
        }

        //lvGiayPhep_SelectionChanged
        private void lvGiayPhep_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Xử lý khi chọn giấy phép trong danh sách
            var selectedGiayPhep = lvGiayPhep.SelectedItem;
            if (selectedGiayPhep != null)
            {
                // Hiển thị thông tin giấy phép đã chọn
                // ...
            }
        }

        //btnLamMoi_Click
        private void btnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            // Làm mới danh sách giấy phép
            // ...
        }

        //btnSua_Click
        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            // Cập nhật thông tin giấy phép đã chọn
            var selectedGiayPhep = lvGiayPhep.SelectedItem;
            if (selectedGiayPhep != null)
            {
                // Mở cửa sổ cập nhật giấy phép
                var updateGiayPhepWindow = new ChiTietGiayPhep();
                updateGiayPhepWindow.ShowDialog();
            }

        }

        //btnThoat_Click
        private void btnThoat_Click(object sender, RoutedEventArgs e)
        {
            // Đóng cửa sổ danh sách giấy phép
            this.Close();
        }

        //btnLicense_Click
        private void btnLicense_Click(object sender, RoutedEventArgs e)
        {
            // Mở cửa sổ giấy phép
            var licenseWindow = new Window();
            licenseWindow.ShowDialog();
        }

    }
}
