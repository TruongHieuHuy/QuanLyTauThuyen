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

namespace QuanLyTauThuyen.Views.Nha
{
    public partial class DanhSachNhaCungCap : Page
    {
        private readonly ContextTauCaDb _dbContext;
        private System.Timers.Timer? _searchTimer; 

        public DanhSachNhaCungCap()
        {
            _dbContext = App.DbContext ?? throw new InvalidOperationException("DbContext is not initialized");
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var data = _dbContext.NhaCungCaps
                .Where(ncc => ncc.IdNguoiDung == App.CurrentUserId)
                .ToList();
            dgNhaCungCap.ItemsSource = data;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var chiTietWindow = new ChiTietNhaCungCap(App.CurrentUserId, _dbContext, 0);
            chiTietWindow.ShowDialog();
            LoadData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaCungCap.SelectedItem is QuanLyTauThuyen.Models.NhaCungCap selectedSupplier)
            {
                var result = MessageBox.Show(
                    $"Bạn có muốn xóa Nhà Cung cấp '{selectedSupplier.TenNCC}' này hay không?",
                    "Xác nhận xóa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _dbContext.NhaCungCaps.Remove(selectedSupplier);
                    _dbContext.SaveChanges();
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để xóa.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaCungCap.SelectedItem is QuanLyTauThuyen.Models.NhaCungCap selectedSupplier)
            {
                // Mở cửa sổ chi tiết ở chế độ chỉ đọc
                var detailWindow = new ChiTietNhaCungCap(App.CurrentUserId, _dbContext, selectedSupplier.IdNCC, isReadOnly: true);
                detailWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để xem chi tiết.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaCungCap.SelectedItem is QuanLyTauThuyen.Models.NhaCungCap selectedSupplier)
            {
                var editWindow = new ChiTietNhaCungCap(App.CurrentUserId, _dbContext, selectedSupplier.IdNCC, isReadOnly: false);
                if (editWindow.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để sửa.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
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
            _searchTimer.Elapsed += (s, args) =>
            {
                _searchTimer?.Stop();
                _searchTimer?.Dispose();
                _searchTimer = null;

                Dispatcher.Invoke(() =>
                {
                    var searchText = txtSearch.Text?.Trim() ?? string.Empty;
                    if (string.IsNullOrEmpty(searchText))
                    {
                        LoadData();
                        return;
                    }

                    var data = _dbContext.NhaCungCaps
                        .Where(ncc => ncc.IdNguoiDung == App.CurrentUserId)
                        .AsEnumerable()
                        .Where(ncc =>
                            ncc.IdNCC.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                            (!string.IsNullOrEmpty(ncc.TenNCC) && ncc.TenNCC.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        )
                        .ToList();

                    dgNhaCungCap.ItemsSource = data;
                });
            };
            _searchTimer.AutoReset = false;
            _searchTimer.Start();
        }
    }
}
