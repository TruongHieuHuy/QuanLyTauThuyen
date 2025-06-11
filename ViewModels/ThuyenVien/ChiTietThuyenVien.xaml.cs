using QuanLyTauThuyen.Data;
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
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.IO;

namespace QuanLyTauThuyen.Views.ThuyenVien
{
    public partial class ChiTietThuyenVien : Window
    {
        private byte[]? _hinhAnhThuyenVien;
        private readonly ContextTauCaDb _contextdb;
        private readonly int _currentUserId;
        private readonly int? _idthuyenVien;
        private readonly bool _isReadOnly;
        internal bool IsValid { get; private set; } = true;
        private QuanLyTauThuyen.Models.ThuyenVien? _thuyenVien;

        public ChiTietThuyenVien(int currentUserId, ContextTauCaDb contextdb, int? IdThuyenVien = null, bool isReadOnly = false)
        {
            InitializeComponent();
            _contextdb = contextdb;
            _currentUserId = currentUserId;
            _idthuyenVien = IdThuyenVien;
            _isReadOnly = isReadOnly;

            if (_currentUserId != App.CurrentUserId)
            {
                _currentUserId = App.CurrentUserId;
            }

            if (!_contextdb.NguoiDungs.Any(nd => nd.IdNguoiDung == _currentUserId))
            {
                MessageBox.Show("Người quản lý không tồn tại trong hệ thống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                IsValid = false;
                this.Close();
                return;
            }

            LoadChucVuList();
            if (_idthuyenVien.HasValue && _idthuyenVien.Value > 0)
            {
                _thuyenVien = _contextdb.ThuyenViens.FirstOrDefault(x => x.IdThuyenVien == _idthuyenVien.Value && x.IdNguoiDung_ThuyenVien == _currentUserId);
                if (_thuyenVien != null)
                {
                    LoadThuyenVienData(_thuyenVien);
                }
            }
            else
            {
                ClearForm();
                if (cboChucVu.Items.Count > 0)
                {
                    cboChucVu.SelectedIndex = 0;
                }
            }

            if (_isReadOnly)
            {
                SetReadOnlyMode();
            }

            btnLuu.Click += btnLuu_Click;
            btnChonHinhAnh.Click += btnChonHinhAnh_Click;
        }

        private void LoadChucVuList()
        {
            var chucVus = _contextdb.ChucVus.ToList();
            cboChucVu.ItemsSource = chucVus;
            cboChucVu.DisplayMemberPath = "TenChucVu";
            cboChucVu.SelectedValuePath = "IdChucVu";
        }

        private void LoadThuyenVienData(QuanLyTauThuyen.Models.ThuyenVien thuyenVien)
        {
            txtHoTen.Text = thuyenVien.HoTenThuyenVien;
            txtCCCD.Text = thuyenVien.CCCD;
            dpNgaySinh.SelectedDate = thuyenVien.NgaySinh;
            txtSoDienThoai.Text = thuyenVien.SDT;
            txtDiaChi.Text = thuyenVien.DiaChi;
            txtGhiChu.Text = thuyenVien.GhiChuThuyenVien;
            cboChucVu.SelectedValue = thuyenVien.IdChucVu;

            if (thuyenVien.HinhAnhThuyenVien != null && thuyenVien.HinhAnhThuyenVien.Length > 0)
            {
                using (var ms = new MemoryStream(thuyenVien.HinhAnhThuyenVien))
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = ms;
                    image.EndInit();
                    imgHinhAnhThuyenVien.Source = image;
                }
            }
        }

        private void ClearForm()
        {
            txtHoTen.Clear();
            txtCCCD.Clear();
            dpNgaySinh.SelectedDate = null;
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtGhiChu.Clear();
            cboChucVu.SelectedIndex = -1;
            imgHinhAnhThuyenVien.Source = null;
            _hinhAnhThuyenVien = null;
        }

        private void SetReadOnlyMode()
        {
            txtHoTen.IsReadOnly = true;
            txtCCCD.IsReadOnly = true;
            dpNgaySinh.IsEnabled = false;
            txtSoDienThoai.IsReadOnly = true;
            txtDiaChi.IsReadOnly = true;
            txtGhiChu.IsReadOnly = true;
            cboChucVu.IsEnabled = false;
            btnChonHinhAnh.IsEnabled = false;
            btnLuu.Visibility = Visibility.Collapsed;
        }


        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            var hoTen = txtHoTen.Text.Trim();
            var chucVu = cboChucVu.SelectedItem as ChucVu;
            var cccd = txtCCCD.Text.Trim();
            var ngaySinh = dpNgaySinh.SelectedDate;
            var sdt = txtSoDienThoai.Text.Trim();
            var diaChi = txtDiaChi.Text.Trim();
            var ghiChu = txtGhiChu.Text.Trim();

            // Validate required fields
            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Họ tên thuyền viên không được để trống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                txtHoTen.Focus();
                return;
            }
            if (chucVu == null)
            {
                MessageBox.Show("Vui lòng chọn chức vụ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                cboChucVu.Focus();
                return;
            }
            if (ngaySinh == null)
            {
                MessageBox.Show("Vui lòng chọn ngày sinh.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                dpNgaySinh.Focus();
                return;
            }

            // Validate age
            var today = DateTime.Today;
            var age = today.Year - ngaySinh.Value.Year;
            if (ngaySinh.Value.Date > today.AddYears(-age)) age--;
            if (age < 18)
            {
                MessageBox.Show("Thuyền viên phải từ 18 tuổi trở lên.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                dpNgaySinh.Focus();
                return;
            }

            // Validate phone
            if (!string.IsNullOrEmpty(sdt) && !Regex.IsMatch(sdt, @"^\d{9,11}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ (chỉ nhập 9-11 số).", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                txtSoDienThoai.Focus();
                return;
            }

            // Validate CCCD
            if (!string.IsNullOrEmpty(cccd))
            {
                if (!Regex.IsMatch(cccd, @"^\d{9,12}$"))
                {
                    MessageBox.Show("CCCD không hợp lệ (chỉ nhập 9-12 số).", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    txtCCCD.Focus();
                    return;
                }

                var existingThuyenVien = _contextdb.ThuyenViens.FirstOrDefault(tv => tv.CCCD == cccd);
                if (existingThuyenVien != null && existingThuyenVien.IdThuyenVien != _idthuyenVien)
                {
                    MessageBox.Show("Số CCCD này đã tồn tại trong hệ thống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    txtCCCD.Focus();
                    return;
                }
            }

            try
            {
                if (_idthuyenVien.HasValue && _idthuyenVien.Value > 0 && _thuyenVien != null)
                {
                    // Update
                    _thuyenVien.HoTenThuyenVien = hoTen;
                    _thuyenVien.IdChucVu = chucVu.IdChucVu;
                    _thuyenVien.CCCD = cccd;
                    _thuyenVien.NgaySinh = ngaySinh;
                    _thuyenVien.SDT = sdt;
                    _thuyenVien.DiaChi = diaChi;
                    _thuyenVien.GhiChuThuyenVien = ghiChu;
                    _thuyenVien.HinhAnhThuyenVien = _hinhAnhThuyenVien;
                    _contextdb.ThuyenViens.Update(_thuyenVien);
                    MessageBox.Show("Cập nhật thuyền viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Add new
                    var thuyenVien = new QuanLyTauThuyen.Models.ThuyenVien
                    {
                        HoTenThuyenVien = hoTen,
                        IdChucVu = chucVu.IdChucVu,
                        CCCD = cccd,
                        NgaySinh = ngaySinh,
                        SDT = sdt,
                        DiaChi = diaChi,
                        GhiChuThuyenVien = ghiChu,
                        IdNguoiDung_ThuyenVien = App.CurrentUserId,
                        HinhAnhThuyenVien = _hinhAnhThuyenVien
                    };
                    _contextdb.ThuyenViens.Add(thuyenVien);
                    MessageBox.Show("Thêm thuyền viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                _contextdb.SaveChanges();
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnChonHinhAnh_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dlg.ShowDialog() == true)
            {
                var image = new BitmapImage(new Uri(dlg.FileName));
                imgHinhAnhThuyenVien.Source = image;

                _hinhAnhThuyenVien = File.ReadAllBytes(dlg.FileName);
            }
        }

        private void btnTaoTaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            if (_thuyenVien == null || _thuyenVien.IdThuyenVien == 0)
            {
                MessageBox.Show("Vui lòng lưu thuyền viên trước khi tạo tài khoản.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var thuyenVienMoiNhat = _contextdb.ThuyenViens.FirstOrDefault(tv => tv.IdThuyenVien == _thuyenVien.IdThuyenVien);
            if (thuyenVienMoiNhat == null)
            {
                MessageBox.Show("Không tìm thấy thuyền viên trong hệ thống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var dangKyWindow = new QuanLyTauThuyen.View.DangKy(thuyenVienMoiNhat, _currentUserId);
            dangKyWindow.ShowDialog();

            _thuyenVien = _contextdb.ThuyenViens.FirstOrDefault(tv => tv.IdThuyenVien == thuyenVienMoiNhat.IdThuyenVien);
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void BtnXemChungChi_Click(object sender, RoutedEventArgs e)
        {
            if (_thuyenVien == null)
            {
                MessageBox.Show("Vui lòng lưu thuyền viên trước khi xem chứng chỉ.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            
            var chungChis = _contextdb.ChungChis
                .Where(cc => cc.IdThuyenVien == _thuyenVien.IdThuyenVien)
                .ToList();

            var chungChiPage = new DanhSachChungChi(_thuyenVien.IdThuyenVien);
            var window = new Window
            {
                Title = "Danh sách chứng chỉ thuyền viên",
                Content = chungChiPage,
                Owner = this,
                Width = 900,
                Height = 600,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F4F8FB"))
            };
            window.ShowDialog();
        }
    }
}
