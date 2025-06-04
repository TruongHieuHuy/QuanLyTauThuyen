using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachNhatKyKhaiThac : Page
    {
        private readonly ContextTauCaDb _dbContext;
        private NguoiDung? _currentUser;
        private Models.ChuyenDi? _selectedChuyenDi;
        private ObservableCollection<QuanLyTauThuyen.Models.NhatKyKhaiThac> _nhatKyList = new();

        public DanhSachNhatKyKhaiThac()
        {
            InitializeComponent();
            _dbContext = App.DbContext ?? throw new InvalidOperationException("Không thể kết nối đến cơ sở dữ liệu");
            
            cbChuyenDi.SelectionChanged += cbChuyenDi_SelectionChanged;
            LoadCurrentUser();
            LoadChuyenDiList();
        }

        public DanhSachNhatKyKhaiThac(int? idChuyenDi = null)
        {
            InitializeComponent();
            _dbContext = App.DbContext ?? throw new InvalidOperationException("Không thể kết nối đến cơ sở dữ liệu");
            cbChuyenDi.SelectionChanged += cbChuyenDi_SelectionChanged;
            LoadCurrentUser();
            LoadChuyenDiList(idChuyenDi);
        }

        private void LoadCurrentUser()
        {
            try
            {
                _currentUser = _dbContext.NguoiDungs.FirstOrDefault(u => u.IdNguoiDung == App.CurrentUserId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin người dùng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadChuyenDiList(int? idChuyenDi = null)
        {
            try
            {
                var chuyenDiList = _dbContext.ChuyenDis
                    .Include(c => c.ConTau)
                    .Where(c => c.ConTau != null && c.ConTau.IdNguoiDung == App.CurrentUserId)
                    .OrderByDescending(c => c.NgayXuatBen)
                    .ToList();

                cbChuyenDi.ItemsSource = chuyenDiList;
                cbChuyenDi.DisplayMemberPath = "IdChuyenDi";
                cbChuyenDi.SelectedValuePath = "IdChuyenDi";
                
                if (chuyenDiList.Count > 0)
                {
                    if (idChuyenDi.HasValue && chuyenDiList.Any(c => c.IdChuyenDi == idChuyenDi.Value))
                    {
                        cbChuyenDi.SelectedValue = idChuyenDi.Value;
                    }
                    else
                    {
                        cbChuyenDi.SelectedIndex = 0;
                    }
                    cbChuyenDi_SelectionChanged(cbChuyenDi, null);
                }
                else
                {
                    MessageBox.Show("Không có chuyến đi nào để hiển thị. Vui lòng tạo chuyến đi trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyến đi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadNhatKyList(int idChuyenDi)
        {
            try
            {
                _nhatKyList.Clear();
                
                var nhatKyList = _dbContext.Set<QuanLyTauThuyen.Models.NhatKyKhaiThac>()
                    .Include(nk => nk.ChuyenDi)
                    .Include(nk => nk.NguoiGhiNhatKy)
                    .Include(nk => nk.ChiTietNhatKyKhaiThacs)
                    .ThenInclude(ct => ct.ThuySan)
                    .Where(nk => nk.IdChuyenDi == idChuyenDi)
                    .OrderByDescending(nk => nk.NgayGioGhiNhatKy)
                    .ToList();

                foreach (var nhatKy in nhatKyList)
                {
                    _nhatKyList.Add(nhatKy);
                }

                dgNhatKyKhaiThac.ItemsSource = _nhatKyList;
                
                // Enable/disable buttons based on available data
                btnThemNhatKy.IsEnabled = true;
                btnSuaNhatKy.IsEnabled = false;
                btnXoaNhatKy.IsEnabled = false;
                btnXemChiTiet.IsEnabled = false;
                btnInNhatKy.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cbChuyenDi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbChuyenDi.SelectedItem is Models.ChuyenDi selectedChuyenDi)
            {
                _selectedChuyenDi = selectedChuyenDi;
                LoadNhatKyList(selectedChuyenDi.IdChuyenDi);
            }
        }

        private void dgNhatKyKhaiThac_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgNhatKyKhaiThac.SelectedItem is QuanLyTauThuyen.Models.NhatKyKhaiThac)
            {
                // Enable action buttons when an item is selected
                btnSuaNhatKy.IsEnabled = true;
                btnXoaNhatKy.IsEnabled = true;
                btnXemChiTiet.IsEnabled = true;
                btnInNhatKy.IsEnabled = true;
            }
            else
            {
                // Disable action buttons when no item is selected
                btnSuaNhatKy.IsEnabled = false;
                btnXoaNhatKy.IsEnabled = false;
                btnXemChiTiet.IsEnabled = false;
                btnInNhatKy.IsEnabled = false;
            }
        }

        private void btnThemNhatKy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedChuyenDi == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyến đi trước khi thêm nhật ký khai thác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Check trip status
                if (_selectedChuyenDi.TrangThaiChuyenDi != "Đang đi" && _selectedChuyenDi.TrangThaiChuyenDi != "Đã hoàn thành")
                {
                    MessageBox.Show("Chỉ có thể thêm nhật ký khai thác cho các chuyến đi đang diễn ra hoặc đã hoàn thành.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Open the detail window for creating a new fishing log
                var detailWindow = new NhatKyKhaiThac.ChiTietNhatKyKhaiThac(_selectedChuyenDi);
                detailWindow.ShowDialog();

                // Reload data after window is closed
                if (_selectedChuyenDi != null)
                {
                    LoadNhatKyList(_selectedChuyenDi.IdChuyenDi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSuaNhatKy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgNhatKyKhaiThac.SelectedItem is QuanLyTauThuyen.Models.NhatKyKhaiThac selectedNhatKy)
                {
                    // Open the detail window for editing the selected fishing log
                    var detailWindow = new NhatKyKhaiThac.ChiTietNhatKyKhaiThac(selectedNhatKy.IdNhatKyKhaiThac);
                    detailWindow.ShowDialog();

                    // Reload data after window is closed
                    if (_selectedChuyenDi != null)
                    {
                        LoadNhatKyList(_selectedChuyenDi.IdChuyenDi);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhật ký khai thác để chỉnh sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnXoaNhatKy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgNhatKyKhaiThac.SelectedItem is QuanLyTauThuyen.Models.NhatKyKhaiThac selectedNhatKy)
                {
                    // Confirm deletion
                    var result = MessageBox.Show(
                        $"Bạn có chắc chắn muốn xóa nhật ký khai thác này không?\nNhật ký: {selectedNhatKy.IdNhatKyKhaiThac}\nTàu: {selectedNhatKy.MaSoTauGhiNhan}",
                        "Xác nhận xóa",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Delete all related ChiTietNhatKyKhaiThac records first
                        var chiTietList = _dbContext.ChiTietNhatKyKhaiThacs
                            .Where(ct => ct.IdNhatKyKhaiThac == selectedNhatKy.IdNhatKyKhaiThac)
                            .ToList();

                        if (chiTietList.Any())
                        {
                            _dbContext.ChiTietNhatKyKhaiThacs.RemoveRange(chiTietList);
                        }

                        // Delete the NhatKyKhaiThac record
                        _dbContext.Set<QuanLyTauThuyen.Models.NhatKyKhaiThac>().Remove(selectedNhatKy);
                        _dbContext.SaveChanges();

                        MessageBox.Show("Đã xóa nhật ký khai thác thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Reload data
                        if (_selectedChuyenDi != null)
                        {
                            LoadNhatKyList(_selectedChuyenDi.IdChuyenDi);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhật ký khai thác để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnXemChiTiet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgNhatKyKhaiThac.SelectedItem is QuanLyTauThuyen.Models.NhatKyKhaiThac selectedNhatKy)
                {
                    // Open the detail window in read-only mode
                    var detailWindow = new NhatKyKhaiThac.ChiTietNhatKyKhaiThac(selectedNhatKy.IdNhatKyKhaiThac, true);
                    detailWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhật ký khai thác để xem chi tiết.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem chi tiết nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnInNhatKy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgNhatKyKhaiThac.SelectedItem is QuanLyTauThuyen.Models.NhatKyKhaiThac selectedNhatKy)
                {
                    MessageBox.Show("Chức năng in nhật ký khai thác đang được phát triển.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Placeholder for printing functionality
                    // Will be implemented in future versions
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhật ký khai thác để in.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDong_Click(object sender, RoutedEventArgs e)
        {
            // This function should be implemented by the parent container/window
            // For a Page, we typically navigate back or switch to another page
            try
            {
                if (this.Parent is Frame parentFrame)
                {
                    parentFrame.Content = null; // Unload this page
                }
                else if (this.Parent is NavigationWindow navWindow)
                {
                    navWindow.Close();
                }
                else if (Window.GetWindow(this) is Window parentWindow)
                {
                    parentWindow.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đóng trang: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}