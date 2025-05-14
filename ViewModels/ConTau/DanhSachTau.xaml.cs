using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;             
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachTau : Page
    {
        private readonly ContextTauCaDb _dbContext;
        private readonly QuanLyTauThuyen.Models.ConTau _selectedBoat;

        public DanhSachTau()
        {
            InitializeComponent();
            _dbContext = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
            LoadUserBoats();
        }

        private void LoadUserBoats()
        {
            var currentUser = App.Current.Properties["CurrentUser"] as NguoiDung;
            if (currentUser == null) return;
            var userBoats = _dbContext.ConTaus.Where(t => t.IdNguoiDung_ChuTau == currentUser.IdNguoiDung).ToList();
            dataGridBoats.ItemsSource = userBoats;
        }

        private void btnAddBoat_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = App.Current.Properties["CurrentUser"] as NguoiDung;
            if (currentUser == null) return;
            var detailWindow = new QuanLyTauThuyen.Views.ConTau.TauDetailWindow();
            if (detailWindow.ShowDialog() == true)
            {
                var newBoat = detailWindow.Boat;
                newBoat.IdNguoiDung_ChuTau = currentUser.IdNguoiDung;
                _dbContext.ConTaus.Add(newBoat);
                _dbContext.SaveChanges();
                LoadUserBoats();
                MessageBox.Show("Thêm tàu thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnEditBoat_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridBoats.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedBoat)
            {
                var boat = _dbContext.ConTaus.FirstOrDefault(t => t.IdTau == selectedBoat.IdTau);
                if (boat != null)
                {
                    var detailWindow = new QuanLyTauThuyen.Views.ConTau.TauDetailWindow(boat);
                    if (detailWindow.ShowDialog() == true)
                    {
                        var updatedBoat = detailWindow.Boat;
                        // Use updatedBoat properties if needed
                        _dbContext.SaveChanges();
                        LoadUserBoats();
                        MessageBox.Show("Cập nhật tàu thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tàu để sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDeleteBoat_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridBoats.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedBoat)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa tàu '{selectedBoat.SoDangKy}'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    var boat = _dbContext.ConTaus.FirstOrDefault(t => t.IdTau == selectedBoat.IdTau);
                    if (boat != null)                                                                                       
                    {
                        _dbContext.ConTaus.Remove(boat);
                        _dbContext.SaveChanges();
                        LoadUserBoats();
                        MessageBox.Show("Xóa tàu thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tàu để xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void dataGridBoats_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridBoats.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedBoat)
            {
                // Handle selection change logic if needed
            }
        }
    }
}