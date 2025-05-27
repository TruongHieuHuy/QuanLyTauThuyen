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
            var userBoats = _dbContext.ConTaus.Where(t => t.IdNguoiDung == currentUser.IdNguoiDung).ToList();
            dataGridBoats.ItemsSource = userBoats;
        }

        private void btnAddBoat_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = App.Current.Properties["CurrentUser"] as NguoiDung;
            if (currentUser == null) return;
            var detailWindow = new QuanLyTauThuyen.Views.ConTau.ChiTietTau();
            if (detailWindow.ShowDialog() == true)
            {
                var newBoat = detailWindow.Boat;
                newBoat.IdNguoiDung = currentUser.IdNguoiDung; // Gán user đã thêm tàu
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
                    var detailWindow = new QuanLyTauThuyen.Views.ConTau.ChiTietTau(boat);
                    if (detailWindow.ShowDialog() == true)
                    {
                        var updatedBoat = detailWindow.Boat;
                        // Đảm bảo không thay đổi IdNguoiDung khi sửa
                        boat.SoDangKy = updatedBoat.SoDangKy;
                        boat.TenChuTau = updatedBoat.TenChuTau;
                        boat.Nghe = updatedBoat.Nghe;
                        boat.CongSuatMay = updatedBoat.CongSuatMay;
                        boat.ChieuDai = updatedBoat.ChieuDai;
                        boat.NamDong = updatedBoat.NamDong;
                        boat.NgayDangKiem = updatedBoat.NgayDangKiem;
                        boat.NgayHetHanDangKiem = updatedBoat.NgayHetHanDangKiem;
                        boat.HinhAnhTau = updatedBoat.HinhAnhTau;
                        boat.TrangThaiTau = updatedBoat.TrangThaiTau;
                        boat.VungHoatDong = updatedBoat.VungHoatDong;
                        boat.GhiChuTau = updatedBoat.GhiChuTau;
                        // Không thay đổi boat.IdNguoiDung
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

        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridBoats.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedBoat)
            {
                // Open the detail window in read-only mode
                var detailWindow = new QuanLyTauThuyen.Views.ConTau.ChiTietTau(selectedBoat);
                // Disable all input controls for read-only view
                detailWindow.txtSoDangKy.IsReadOnly = true;
                detailWindow.txtOwnerId.IsReadOnly = true;
                detailWindow.txtType.IsReadOnly = true;
                detailWindow.txtCapacity.IsReadOnly = true;
                detailWindow.txtLength.IsReadOnly = true;
                detailWindow.txtYear.IsReadOnly = true;
                detailWindow.dpNgayDangKiem.IsEnabled = false;
                detailWindow.dpNgayHetHan.IsEnabled = false;
                detailWindow.cbStatus.IsEnabled = false;
                detailWindow.txtArea.IsReadOnly = true;
                detailWindow.txtNote.IsReadOnly = true;
                detailWindow.btnChooseImage.IsEnabled = false;
                detailWindow.btnSave.Visibility = Visibility.Collapsed;
                // Optionally, disable cancel button or change its text to "Đóng"
                detailWindow.btnCancel.Content = "Đóng";
                detailWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tàu để xem chi tiết!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnLiscense_Click(object sender, RoutedEventArgs e)
        {
            // Open Window DanhSachGiayPhep with Ship's Id Current for list Own'Lincese
            if (dataGridBoats.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedBoat)
            {
                var licenseWindow = new QuanLyTauThuyen.Views.ConTau.DanhSachGiayPhep(selectedBoat.IdTau);
                licenseWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tàu để xem giấy phép!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void dataGridBoats_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridBoats.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedBoat)
            {
                // Handle selection change logic if needed
            }
        }

        //btnLicense_Click
        private void btnLicense_Click(object sender, RoutedEventArgs e)
        {
            // Open Window DanhSachGiayPhep with Ship's Id Current for list Own'Lincese
            if (dataGridBoats.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedBoat)
            {
                var licenseWindow = new QuanLyTauThuyen.Views.ConTau.DanhSachGiayPhep(selectedBoat.IdTau);
                licenseWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn tàu để xem giấy phép!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}