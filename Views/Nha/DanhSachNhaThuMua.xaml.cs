using QuanLyTauThuyen.Data;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Views.Nha;

namespace QuanLyTauThuyen.Views.Nha
{
   
    public partial class DanhSachNhaThuMua : Page
    {
        private readonly ContextTauCaDb _dbContext;
        private System.Timers.Timer? _searchTimer;

        public DanhSachNhaThuMua()
        {
            _dbContext = App.DbContext ?? throw new InvalidOperationException("DbContext is not initialized");
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var data = _dbContext.NhaThuMuas
                .Where(ntm => ntm.IdNguoiDung == App.CurrentUserId)
                .ToList();
            dgNhaThuMua.ItemsSource = data;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var chiTietWindow = new ChiTietNhaThuMua(App.CurrentUserId, _dbContext, 0);
            chiTietWindow.ShowDialog();
            LoadData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaThuMua.SelectedItem is NhaThuMua selectedBuyer)
            {
                var result = MessageBox.Show(
                    $"Bạn có muốn xóa Nhà Thu Mua '{selectedBuyer.TenNTM}' này hay không?",
                    "Xác nhận xóa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _dbContext.NhaThuMuas.Remove(selectedBuyer);
                    _dbContext.SaveChanges();
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà thu mua để xóa.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaThuMua.SelectedItem is NhaThuMua selectedBuyer)
            {
                var detailWindow = new ChiTietNhaThuMua(App.CurrentUserId, _dbContext, selectedBuyer.IdNTM, isReadOnly: true);
                detailWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà thu mua để xem chi tiết.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaThuMua.SelectedItem is NhaThuMua selectedBuyer)
            {
                var editWindow = new ChiTietNhaThuMua(App.CurrentUserId, _dbContext, selectedBuyer.IdNTM, isReadOnly: false);
                if (editWindow.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà thu mua để sửa.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Information);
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

                    var data = _dbContext.NhaThuMuas
                        .Where(ntm => ntm.IdNguoiDung == App.CurrentUserId)
                        .AsEnumerable()
                        .Where(ntm =>
                            ntm.IdNTM.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                            (!string.IsNullOrEmpty(ntm.TenNTM) && ntm.TenNTM.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        )
                        .ToList();

                    dgNhaThuMua.ItemsSource = data;
                });
            };
            _searchTimer.AutoReset = false;
            _searchTimer.Start();
        }
    }
}
