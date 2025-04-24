using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.ChuyenDi
{
    /// <summary>
    /// Interaction logic for DanhSachChuyenDi.xaml
    /// </summary>
    public partial class DanhSachChuyenDi : Page
    {
        public readonly ContextTauCaDb _context;
        private ObservableCollection<Models.ChuyenDi> _chuyenDis;
        private Models.ChuyenDi _currentChuyenDi;

        public DanhSachChuyenDi()
        {
            InitializeComponent();
            _currentChuyenDi = new Models.ChuyenDi();
            DataContext = _currentChuyenDi;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Load ChuyenDi data with related ConTau information
                var chuyenDis = _context.ChuyenDis
                    .Include(c => c.ConTau)
                    .ToList();

                _chuyenDis = new ObservableCollection<Models.ChuyenDi>(chuyenDis);
                dataGridTrips.ItemsSource = _chuyenDis;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi tải dữ liệu: {ex.Message}",
                                "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            _currentChuyenDi = new Models.ChuyenDi
            {
                NgayDi = DateTime.Now,
                NgayVe = DateTime.Now.AddDays(7),
                TrangThai = "Chuẩn Bị"
            };
            DataContext = _currentChuyenDi;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate input
                if (_currentChuyenDi.IdTau <= 0)
                {
                    MessageBox.Show("Vui lòng chọn tàu.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_currentChuyenDi.NgayDi > _currentChuyenDi.NgayVe)
                {
                    MessageBox.Show("Ngày đi không thể sau ngày về.", "Thông báo",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Set creation timestamp
                _currentChuyenDi.CreatedAt = DateTime.Now;
                _currentChuyenDi.LastModifiedAt = DateTime.Now;

                // Add to database
                _context.ChuyenDis.Add(_currentChuyenDi);
                _context.SaveChanges();

                // Refresh the list
                LoadData();
                ClearForm();

                MessageBox.Show("Thêm chuyến đi thành công.", "Thông báo",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_currentChuyenDi == null || _currentChuyenDi.IdChuyenDi == 0)
                {
                    MessageBox.Show("Vui lòng chọn chuyến đi để cập nhật.", "Thông báo",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Update timestamp
                _currentChuyenDi.LastModifiedAt = DateTime.Now;

                // Update in database
                _context.ChuyenDis.Update(_currentChuyenDi);
                _context.SaveChanges();

                // Refresh the list
                LoadData();
                ClearForm();

                MessageBox.Show("Cập nhật chuyến đi thành công.", "Thông báo",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_currentChuyenDi == null || _currentChuyenDi.IdChuyenDi == 0)
            {
                MessageBox.Show("Vui lòng chọn chuyến đi để xóa.", "Thông báo",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa chuyến đi này không?",
                                        "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var chuyenDiToDelete = _context.ChuyenDis.Find(_currentChuyenDi.IdChuyenDi);
                    if (chuyenDiToDelete != null)
                    {
                        _context.ChuyenDis.Remove(chuyenDiToDelete);
                        _context.SaveChanges();
                        LoadData();
                        ClearForm();
                        MessageBox.Show("Xóa chuyến đi thành công.", "Thông báo",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể xóa chuyến đi này: {ex.Message}", "Lỗi",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void dataGridTrips_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridTrips.SelectedItem is Models.ChuyenDi selectedChuyenDi)
            {
                _currentChuyenDi = selectedChuyenDi;
                DataContext = _currentChuyenDi;
            }
        }
    }
}