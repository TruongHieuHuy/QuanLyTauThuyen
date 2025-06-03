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
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Data;

namespace QuanLyTauThuyen.Views.ConTau
{
    /// <summary>
    /// Interaction logic for DanhSachGiayPhep.xaml
    /// </summary>
    public partial class DanhSachGiayPhep : Window
    {
        private readonly int _idTau;
        private readonly int? _idThuyenVien;
        private readonly ContextTauCaDb _dbContext;
        private readonly List<string> _requiredLicenses = new()
        {
            "Giấy chứng nhận đăng ký tàu cá",
            "Giấy phép khai thác thủy sản",
            "Giấy phép khai thác", // allow both for flexibility
            "Giấy chứng nhận an toàn kỹ thuật tàu cá",
            "Giấy chứng nhận vệ sinh an toàn thực phẩm"
        };

        public DanhSachGiayPhep(int idTau)
        {
            InitializeComponent();
            _idTau = idTau;
            _dbContext = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
            UpdateLicenseChecklist();
        }

        public DanhSachGiayPhep(int? idThuyenVien)
        {
            InitializeComponent();
            _idThuyenVien = idThuyenVien;
            _dbContext = App.DbContext ?? new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
            LoadGiayPhepForThuyenVien();
        }

        private void UpdateLicenseChecklist()
        {
            var licenses = _dbContext.GiayPheps.Where(gp => gp.IdTau == _idTau).ToList();
            // 1. Giấy chứng nhận đăng ký tàu cá
            txtCheck_DangKyTauCa.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("đăng ký tàu cá", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
            // 2. Giấy phép khai thác thủy sản (or Giấy phép khai thác)
            txtCheck_KhaiThac.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("khai thác", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
            // 3. Giấy chứng nhận an toàn kỹ thuật tàu cá
            txtCheck_AnToanKyThuat.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("an toàn kỹ thuật", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
            // 4. Giấy chứng nhận vệ sinh an toàn thực phẩm
            txtCheck_VeSinhATTP.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("vệ sinh an toàn thực phẩm", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
        }

        private void LoadGiayPhepForThuyenVien()
        {
            if (_idThuyenVien.HasValue)
            {
                var licenses = _dbContext.GiayPheps.Where(gp => gp.IdTau == _idThuyenVien.Value).ToList();
                lvGiayPhep.ItemsSource = licenses;
                // Update checklist if needed
            }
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
