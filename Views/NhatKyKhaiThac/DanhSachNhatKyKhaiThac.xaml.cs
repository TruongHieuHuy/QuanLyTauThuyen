using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Views.NhatKyKhaiThac;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachNhatKyKhaiThac : Page
    {
        private readonly ContextTauCaDb _dbContext;
        private NguoiDung _currentUser;
        private Models.ConTau _selectedTau;
        private Models.ThuyenVien _selectedThuyenTruong;

        public DanhSachNhatKyKhaiThac()
        {
            InitializeComponent();
            _dbContext = App.DbContext ?? new ContextTauCaDb(new DbContextOptions<ContextTauCaDb>());
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                // Load current user information
                _currentUser = _dbContext.NguoiDungs
                    .FirstOrDefault(u => u.IdNguoiDung == App.CurrentUserId);

                if (_currentUser == null)
                {
                    MessageBox.Show("Không thể tải thông tin người dùng. Vui lòng đăng nhập lại.",
                        "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Get user's boats
                var userBoats = _dbContext.ConTaus
                    .Where(t => t.IdNguoiDung == App.CurrentUserId)
                    .ToList();

                if (userBoats.Count > 0)
                {
                    _selectedTau = userBoats.FirstOrDefault();

                    // Fill in boat owner info
                    var txtHoTenChuTau = FindTextBoxInGrid(0, 1);
                    if (txtHoTenChuTau != null)
                    {
                        txtHoTenChuTau.Text = _currentUser.HoTen;
                    }

                    // Fill in boat registration number
                    var txtSoDangKyTau = FindTextBoxInGrid(1, 1);
                    if (txtSoDangKyTau != null && _selectedTau != null)
                    {
                        txtSoDangKyTau.Text = _selectedTau.SoDangKy;
                    }

                    // Fill in boat length
                    var txtChieuDaiTau = FindTextBoxInGrid(1, 3);
                    if (txtChieuDaiTau != null && _selectedTau != null)
                    {
                        txtChieuDaiTau.Text = _selectedTau.ChieuDai?.ToString();
                    }

                    // Fill in engine power
                    var txtCongSuatMayChinh = FindTextBoxInGrid(2, 1);
                    if (txtCongSuatMayChinh != null && _selectedTau != null)
                    {
                        txtCongSuatMayChinh.Text = _selectedTau.CongSuatMay;
                    }

                    // Fill in license number if available
                    var latestLicense = _dbContext.GiayPheps
                        .Where(gp => gp.IdTau == _selectedTau.IdTau)
                        .OrderByDescending(gp => gp.NgayHetHan)
                        .FirstOrDefault();

                    if (latestLicense != null)
                    {
                        var txtSoGiayPhep = FindTextBoxInGrid(2, 3);
                        if (txtSoGiayPhep != null)
                        {
                            txtSoGiayPhep.Text = latestLicense.SoGiayPhep;
                        }

                        var dateLicenseExpiry = FindDatePickerInGrid(3, 1);
                        if (dateLicenseExpiry != null)
                        {
                            dateLicenseExpiry.SelectedDate = latestLicense.NgayHetHan;
                        }
                    }

                    // Find captain (ThuyenTruong) for the selected boat
                    var captains = _dbContext.ThuyenViens
                        .Include(tv => tv.ChucVu)
                        .Where(tv => tv.IdNguoiDung_ThuyenVien == App.CurrentUserId &&
                               tv.ChucVu != null && tv.ChucVu.TenChucVu.Contains("Trưởng"))
                        .ToList();

                    if (captains.Count > 0)
                    {
                        _selectedThuyenTruong = captains.FirstOrDefault();

                        var txtHoTenThuyenTruong = FindTextBoxInGrid(0, 3);
                        if (txtHoTenThuyenTruong != null && _selectedThuyenTruong != null)
                        {
                            txtHoTenThuyenTruong.Text = _selectedThuyenTruong.HoTenThuyenVien;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private TextBox FindTextBoxInGrid(int row, int column)
        {
            var grid = FindFirstDescendant<Grid>(this);
            if (grid == null) return null;

            foreach (UIElement element in grid.Children)
            {
                if (element is TextBox textBox &&
                    Grid.GetRow(element) == row &&
                    Grid.GetColumn(element) == column)
                {
                    return textBox;
                }
            }
            return null;
        }

        private DatePicker FindDatePickerInGrid(int row, int column)
        {
            var grid = FindFirstDescendant<Grid>(this);
            if (grid == null) return null;

            foreach (UIElement element in grid.Children)
            {
                if (element is DatePicker datePicker &&
                    Grid.GetRow(element) == row &&
                    Grid.GetColumn(element) == column)
                {
                    return datePicker;
                }
            }
            return null;
        }

        private static T FindFirstDescendant<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            int childCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T found)
                {
                    return found;
                }

                var result = FindFirstDescendant<T>(child);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (textBox.Foreground == Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                // Determine placeholder text based on the textbox's initial text
                string placeholderText = "";

                if (textBox.Tag != null)
                {
                    placeholderText = textBox.Tag.ToString();
                }
                else if (textBox.Name.Contains("ViDo"))
                {
                    placeholderText = "Vĩ độ";
                }
                else if (textBox.Name.Contains("KinhDo"))
                {
                    placeholderText = "Kinh độ";
                }
                else
                {
                    // Default placeholder or get from initial text
                    placeholderText = textBox.Text.Length > 0 ? textBox.Text : "Nhập thông tin";
                }

                textBox.Text = placeholderText;
                textBox.Foreground = Brushes.Gray;
            }
        }

        private void ThemLoaiButton_Click(object sender, RoutedEventArgs e)
        {
            // Lấy các controls trong grid
            Grid parentGrid = (sender as Button).Parent as Grid;
            TextBox txtTenLoai = parentGrid.Children[0] as TextBox;
            TextBox txtSoLuong = parentGrid.Children[1] as TextBox;

            // Kiểm tra dữ liệu đầu vào
            if (txtTenLoai == null || txtSoLuong == null)
                return;

            string tenLoai = txtTenLoai.Text;
            if (txtTenLoai.Foreground == Brushes.Gray || string.IsNullOrWhiteSpace(tenLoai))
            {
                MessageBox.Show("Vui lòng nhập tên loài.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string soLuongText = txtSoLuong.Text;
            if (txtSoLuong.Foreground == Brushes.Gray || string.IsNullOrWhiteSpace(soLuongText) || !decimal.TryParse(soLuongText, out decimal soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        private TextBox FindTongSanLuongTextBox()
        {
            // Tìm TextBox tổng sản lượng dựa trên cấu trúc của grid
            var borderElements = LogicalTreeHelper.GetChildren(this)
                .OfType<ScrollViewer>()
                .SelectMany(sv => LogicalTreeHelper.GetChildren(sv).Cast<UIElement>())
                .OfType<StackPanel>()
                .SelectMany(sp => sp.Children.Cast<UIElement>())
                .OfType<Border>();

            foreach (var border in borderElements)
            {
                var meKhaiThacPanel = LogicalTreeHelper.GetChildren(border).OfType<StackPanel>().FirstOrDefault();
                if (meKhaiThacPanel != null)
                {
                    var grid = meKhaiThacPanel.Children.OfType<Grid>().FirstOrDefault();
                    if (grid != null)
                    {
                        var tongSanLuongTextBox = grid.Children.OfType<TextBox>().LastOrDefault();
                        return tongSanLuongTextBox;
                    }
                }
            }
            return null;
        }

        private void ThemMeKhaiThacButton_Click(object sender, RoutedEventArgs e)
        {
            // Lấy dữ liệu từ form
            try
            {
                // Tìm các controls cần thiết
                var gridParent = ((Button)sender).Parent as StackPanel;
                if (gridParent == null) return;

                var grid = gridParent.Children.OfType<Grid>().FirstOrDefault();
                if (grid == null) return;

                // Lấy mẻ thứ
                var txtMeThu = FindTextBoxInGrid(grid, 0, 1);
                if (txtMeThu == null || !int.TryParse(txtMeThu.Text, out int meThu))
                {
                    MessageBox.Show("Vui lòng nhập số mẻ hợp lệ.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Thời điểm thả
                var thoiDiemThaSP = FindStackPanelInGrid(grid, 1, 1);
                if (thoiDiemThaSP == null) return;

                var txtGioTha = thoiDiemThaSP.Children.OfType<TextBox>().FirstOrDefault();
                var dpNgayTha = thoiDiemThaSP.Children.OfType<DatePicker>().FirstOrDefault();

                if (txtGioTha == null || dpNgayTha == null || dpNgayTha.SelectedDate == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thời điểm thả.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Vị trí thả
                var viTriThaSP = FindStackPanelInGrid(grid, 1, 3);
                if (viTriThaSP == null) return;

                var txtViDoTha = viTriThaSP.Children.OfType<TextBox>().FirstOrDefault();
                var txtKinhDoTha = viTriThaSP.Children.OfType<TextBox>().LastOrDefault();

                if (txtViDoTha == null || txtKinhDoTha == null ||
                    txtViDoTha.Foreground == Brushes.Gray || txtKinhDoTha.Foreground == Brushes.Gray)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ vị trí thả.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Thời điểm thu
                var thoiDiemThuSP = FindStackPanelInGrid(grid, 2, 1);
                if (thoiDiemThuSP == null) return;

                var txtGioThu = thoiDiemThuSP.Children.OfType<TextBox>().FirstOrDefault();
                var dpNgayThu = thoiDiemThuSP.Children.OfType<DatePicker>().FirstOrDefault();

                if (txtGioThu == null || dpNgayThu == null || dpNgayThu.SelectedDate == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thời điểm thu.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Vị trí thu
                var viTriThuSP = FindStackPanelInGrid(grid, 2, 3);
                if (viTriThuSP == null) return;

                var txtViDoThu = viTriThuSP.Children.OfType<TextBox>().FirstOrDefault();
                var txtKinhDoThu = viTriThuSP.Children.OfType<TextBox>().LastOrDefault();

                if (txtViDoThu == null || txtKinhDoThu == null ||
                    txtViDoThu.Foreground == Brushes.Gray || txtKinhDoThu.Foreground == Brushes.Gray)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ vị trí thu.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Tổng sản lượng
                var txtTongSanLuong = FindTextBoxInGrid(grid, 5, 1);
                if (txtTongSanLuong == null || !decimal.TryParse(txtTongSanLuong.Text, out decimal tongSanLuong))
                {
                    MessageBox.Show("Vui lòng nhập tổng sản lượng hợp lệ.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Tạo giờ thả và thu
                TimeSpan gioTha;
                if (!TimeSpan.TryParse(txtGioTha.Text, out gioTha))
                {
                    MessageBox.Show("Giờ thả không hợp lệ. Vui lòng nhập theo định dạng HH:mm.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                TimeSpan gioThu;
                if (!TimeSpan.TryParse(txtGioThu.Text, out gioThu))
                {
                    MessageBox.Show("Giờ thu không hợp lệ. Vui lòng nhập theo định dạng HH:mm.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DateTime thoiDiemTha = dpNgayTha.SelectedDate.Value.Add(gioTha);
                DateTime thoiDiemThu = dpNgayThu.SelectedDate.Value.Add(gioThu);

                if (thoiDiemThu <= thoiDiemTha)
                {
                    MessageBox.Show("Thời điểm thu phải sau thời điểm thả.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Thêm mẻ mới vào danh sách
                //var meModel = new MeKhaiThacView
                //{
                //    MeThu = meThu,
                //    ThoiDiemTha = thoiDiemTha,
                //    ViDoTha = txtViDoTha.Text,
                //    KinhDoTha = txtKinhDoTha.Text,
                //    ThoiDiemThu = thoiDiemThu,
                //    ViDoThu = txtViDoThu.Text,
                //    KinhDoThu = txtKinhDoThu.Text,
                //    TongSanLuong = tongSanLuong
                //};

                txtGioTha.Text = "00:00";
                txtGioThu.Text = "00:00";
                dpNgayTha.SelectedDate = DateTime.Today;
                dpNgayThu.SelectedDate = DateTime.Today;

                txtViDoTha.Text = "Vĩ độ";
                txtViDoTha.Foreground = Brushes.Gray;
                txtKinhDoTha.Text = "Kinh độ";
                txtKinhDoTha.Foreground = Brushes.Gray;

                txtViDoThu.Text = "Vĩ độ";
                txtViDoThu.Foreground = Brushes.Gray;
                txtKinhDoThu.Text = "Kinh độ";
                txtKinhDoThu.Foreground = Brushes.Gray;

                txtTongSanLuong.Text = "";

                MessageBox.Show("Đã thêm mẻ khai thác vào nhật ký.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi thêm mẻ khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private TextBox FindTextBoxInGrid(Grid grid, int row, int column)
        {
            foreach (UIElement element in grid.Children)
            {
                if (element is TextBox textBox &&
                    Grid.GetRow(element) == row &&
                    Grid.GetColumn(element) == column)
                {
                    return textBox;
                }
            }
            return null;
        }

        private StackPanel FindStackPanelInGrid(Grid grid, int row, int column)
        {
            foreach (UIElement element in grid.Children)
            {
                if (element is StackPanel stackPanel &&
                    Grid.GetRow(element) == row &&
                    Grid.GetColumn(element) == column)
                {
                    return stackPanel;
                }
            }
            return null;
        }

        // Xem chi tiết một nhật ký khai thác
        private void XemChiTietNhatKy_Click(object sender, RoutedEventArgs e)
        {
            // Giả lập mở chi tiết nhật ký với ID 1
            // Trong thực tế, cần lấy ID thật từ database
            int idNhatKyKhaiThac = 1;
            QuanLyTauThuyen.Views.NhatKyKhaiThac.ChiTietNhatKyKhaiThac chiTietWindow =
                new QuanLyTauThuyen.Views.NhatKyKhaiThac.ChiTietNhatKyKhaiThac(idNhatKyKhaiThac);
            chiTietWindow.ShowDialog();
        }
    }
}