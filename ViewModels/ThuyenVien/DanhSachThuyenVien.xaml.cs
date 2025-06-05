using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Views.Nha;
using QuanLyTauThuyen.Views.ThuyenVien;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.EntityFrameworkCore;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachThuyenVien : Page
    {
        private readonly ContextTauCaDb _dbContext;
        private System.Timers.Timer? _searchTimer;

        public bool IsValid { get; private set; } = true;

        public DanhSachThuyenVien()
        {
            InitializeComponent(); 
            _dbContext = App.DbContext ?? throw new InvalidOperationException("DbContext is not initialized");
            
            if (App.CurrentUserId <= 0) 
            {
                MessageBox.Show($"Bạn chưa đăng nhập hoặc không có quyền truy cập. (CurrentUserId: {App.CurrentUserId})", 
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                IsValid = false;
                return;
            }

            LoadThuyenVien();
        }

        private void LoadThuyenVien()
        {
            try
            {
                var thuyenViens = _dbContext.ThuyenViens
                    .Include(tv => tv.ChucVu) 
                    .Where(tv => tv.IdNguoiDung_ThuyenVien == App.CurrentUserId)
                    .ToList();
                dgThuyenVien.ItemsSource = thuyenViens;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading crew list: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var chiTietWindow = new ChiTietThuyenVien(App.CurrentUserId, _dbContext, null);
            if (chiTietWindow.IsValid && chiTietWindow.ShowDialog() == true)
            {
                LoadThuyenVien();
            }
        }

        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (dgThuyenVien.SelectedItem is QuanLyTauThuyen.Models.ThuyenVien selectedCrew)
            {
                var detailWindow = new ChiTietThuyenVien(App.CurrentUserId, _dbContext, selectedCrew.IdThuyenVien, isReadOnly: true);
                if (detailWindow.IsValid)
                {
                    detailWindow.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một thuyền viên để xem chi tiết.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgThuyenVien.SelectedItem is QuanLyTauThuyen.Models.ThuyenVien selectedCrew)
            {
                var editWindow = new ChiTietThuyenVien(App.CurrentUserId, _dbContext, selectedCrew.IdThuyenVien, isReadOnly: false);
                if (editWindow.IsValid && editWindow.ShowDialog() == true)
                {
                    LoadThuyenVien();
                   
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một thuyền viên để sửa thông tin.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgThuyenVien.SelectedItem is QuanLyTauThuyen.Models.ThuyenVien selectedCrew)
            {
                var result = MessageBox.Show(
                    $"Bạn có muốn xóa Thuyền viên '{selectedCrew.HoTenThuyenVien}' này hay không?",
                    "Xác nhận xóa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _dbContext.ThuyenViens.Remove(selectedCrew);
                    _dbContext.SaveChanges();
                    MessageBox.Show("Đã xóa thuyền viên", "Thông báo");
                    LoadThuyenVien();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một thuyền viên để xóa.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_searchTimer != null)
            {
                _searchTimer.Stop();
                _searchTimer.Dispose();
            }

            _searchTimer = new System.Timers.Timer(500);
            _searchTimer.AutoReset = false;
            _searchTimer.Elapsed += (s, args) =>
            {
                Dispatcher.Invoke(() =>
                {
                    string searchText = txtSearch.Text.Trim().ToLower();
                    var filtered = _dbContext.ThuyenViens
                        .Include(tv => tv.ChucVu) 
                        .Where(tv =>
                            (string.IsNullOrEmpty(searchText)) ||
                            tv.IdThuyenVien.ToString().Contains(searchText) ||
                            tv.HoTenThuyenVien.ToLower().Contains(searchText) ||
                            (tv.ChucVu != null && tv.ChucVu.TenChucVu.ToLower().Contains(searchText)) 
                        )
                        .ToList();

                    dgThuyenVien.ItemsSource = filtered;
                });
            };
            _searchTimer.Start();
        }
        private void btnHopDongLaoDong_Click(object sender, RoutedEventArgs e)
        {
            var hopDongWindow = new QuanLyTauThuyen.ViewModels.ThuyenVien.HopDongLaoDong();
            hopDongWindow.Owner = Window.GetWindow(this);
            hopDongWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            hopDongWindow.ShowDialog();
        }
    }
}