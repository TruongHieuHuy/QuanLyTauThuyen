using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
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
        private readonly ContextTauCaDb _dbContext;
        private GiayPhep? _selectedGiayPhep;
        private byte[]? _hinhAnhBytes;

        public DanhSachGiayPhep(int idTau)
        {
            InitializeComponent();
            _idTau = idTau;
            _dbContext = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
            LoadGiayPhepList();
            UpdateLicenseChecklist();
            lvGiayPhep.SelectionChanged += lvGiayPhep_SelectionChanged;
            btnThemSua.Click += btnThemSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnDongChiTiet.Click += btnDongChiTiet_Click;
            btnChonHinhAnh.Click += btnChonHinhAnh_Click;
        }

        private void LoadGiayPhepList()
        {
            var licenses = _dbContext.GiayPheps.Where(gp => gp.IdTau == _idTau).ToList();
            lvGiayPhep.ItemsSource = licenses;
        }

        private void UpdateLicenseChecklist()
        {
            var licenses = _dbContext.GiayPheps.Where(gp => gp.IdTau == _idTau).ToList();
            txtCheck_DangKyTauCa.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("đăng ký tàu cá", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
            txtCheck_KhaiThac.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("khai thác", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
            txtCheck_AnToanKyThuat.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("an toàn kỹ thuật", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
            txtCheck_VeSinhATTP.Text = licenses.Any(gp => gp.TenGiayPhep.Trim().Contains("vệ sinh an toàn thực phẩm", StringComparison.OrdinalIgnoreCase)) ? "✔" : "✘";
        }

        private void lvGiayPhep_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedGiayPhep = lvGiayPhep.SelectedItem as GiayPhep;
            if (_selectedGiayPhep != null)
            {
                txtTenGiayPhep.Text = _selectedGiayPhep.TenGiayPhep;
                txtSoGiayPhep.Text = _selectedGiayPhep.SoGiayPhep;
                txtNoiCap.Text = _selectedGiayPhep.NoiCap;
                dpNgayCap.SelectedDate = _selectedGiayPhep.NgayCap;
                dpNgayHetHan.SelectedDate = _selectedGiayPhep.NgayHetHan;
                txtMoTaGiayPhep.Text = _selectedGiayPhep.MoTaGiayPhep;
                _hinhAnhBytes = _selectedGiayPhep.HinhAnh;
                txtHinhAnh.Text = "";
                imgPreview.Source = null;
                if (_hinhAnhBytes != null && _hinhAnhBytes.Length > 0)
                {
                    using var ms = new System.IO.MemoryStream(_hinhAnhBytes);
                    var img = new BitmapImage();
                    img.BeginInit();
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.StreamSource = ms;
                    img.EndInit();
                    img.Freeze();
                    imgPreview.Source = img;
                }
            }
            else
            {
                ClearDetailForm();
            }
        }

        private void btnThemSua_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenGiayPhep.Text) ||
                string.IsNullOrWhiteSpace(txtSoGiayPhep.Text) ||
                !dpNgayCap.SelectedDate.HasValue)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dpNgayHetHan.SelectedDate.HasValue && dpNgayHetHan.SelectedDate < dpNgayCap.SelectedDate)
            {
                MessageBox.Show("Ngày hết hạn không thể trước ngày cấp.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (_hinhAnhBytes == null || _hinhAnhBytes.Length == 0)
            {
                MessageBox.Show("Vui lòng chọn hình ảnh cho giấy phép.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            GiayPhep gp;
            if (_selectedGiayPhep != null)
            {
                gp = _dbContext.GiayPheps.First(x => x.IdGiayPhep == _selectedGiayPhep.IdGiayPhep);
            }
            else
            {
                gp = new GiayPhep();
                gp.IdTau = _idTau;
                _dbContext.GiayPheps.Add(gp);
            }
            gp.TenGiayPhep = txtTenGiayPhep.Text.Trim();
            gp.SoGiayPhep = txtSoGiayPhep.Text.Trim();
            gp.NoiCap = txtNoiCap.Text.Trim();
            gp.NgayCap = dpNgayCap.SelectedDate.Value;
            gp.NgayHetHan = dpNgayHetHan.SelectedDate;
            gp.MoTaGiayPhep = txtMoTaGiayPhep.Text.Trim();
            gp.HinhAnh = _hinhAnhBytes;

            try
            {
                _dbContext.SaveChanges();
                MessageBox.Show("Lưu giấy phép thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadGiayPhepList();
                UpdateLicenseChecklist();
                ClearDetailForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu giấy phép: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGiayPhep == null)
            {
                MessageBox.Show("Vui lòng chọn giấy phép để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa giấy phép này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dbContext.GiayPheps.Remove(_selectedGiayPhep);
                    _dbContext.SaveChanges();
                    MessageBox.Show("Xóa giấy phép thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadGiayPhepList();
                    UpdateLicenseChecklist();
                    ClearDetailForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa giấy phép: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnChonHinhAnh_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                txtHinhAnh.Text = dlg.FileName;
                try
                {
                    _hinhAnhBytes = System.IO.File.ReadAllBytes(dlg.FileName);
                    var image = new BitmapImage();
                    using (var stream = new System.IO.FileStream(dlg.FileName, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                        image.Freeze();
                    }
                    imgPreview.Source = image;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tải hình ảnh: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnDongChiTiet_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ClearDetailForm()
        {
            txtTenGiayPhep.Text = "";
            txtSoGiayPhep.Text = "";
            txtNoiCap.Text = "";
            dpNgayCap.SelectedDate = null;
            dpNgayHetHan.SelectedDate = null;
            txtMoTaGiayPhep.Text = "";
            txtHinhAnh.Text = "";
            imgPreview.Source = null;
            _selectedGiayPhep = null;
            _hinhAnhBytes = null;
        }
    }
}