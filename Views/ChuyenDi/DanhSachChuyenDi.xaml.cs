using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyTauThuyen.Views.ChuyenDi
{
    public partial class DanhSachChuyenDi : Page
    {
        private readonly ContextTauCaDb _dbContext;

        public DanhSachChuyenDi()
        {
            InitializeComponent();
            _dbContext = App.DbContext ?? new ContextTauCaDb(new DbContextOptions<ContextTauCaDb>());
            
            // Set up event handlers
            btnAddTrip.Click += BtnAddTrip_Click;
            btnEditTrip.Click += BtnEditTrip_Click;
            btnDeleteTrip.Click += BtnDeleteTrip_Click;
            
            LoadUserTrips();
        }

        private void LoadUserTrips()
        {
            try
            {
                int currentUserId = App.CurrentUserId;
                var userTrips = _dbContext.ChuyenDis
                    .Include(c => c.ConTau)
                    .Include(c => c.ThuyenTruong)
                    .Where(c => c.ConTau.IdNguoiDung_ChuTau == currentUserId)
                    .OrderByDescending(c => c.NgayXuatBen)
                    .ToList();

                // Cập nhật trạng thái chuyến đi theo ngày hiện tại
                DateTime today = DateTime.Today;
                foreach (var trip in userTrips)
                {
                    if (trip.NgayXuatBen.HasValue && today < trip.NgayXuatBen.Value.Date)
                    {
                        trip.TrangThaiChuyenDi = "Sẵn sàng đi";
                    }
                    else if (trip.NgayCapBen.HasValue && today > trip.NgayCapBen.Value.Date)
                    {
                        trip.TrangThaiChuyenDi = "Đã hoàn thành";
                    }
                    else if (trip.NgayXuatBen.HasValue && today >= trip.NgayXuatBen.Value.Date &&
                             (!trip.NgayCapBen.HasValue || today <= trip.NgayCapBen.Value.Date))
                    {
                        trip.TrangThaiChuyenDi = "Đang đi";
                    }
                }

                dataGridTrips.ItemsSource = userTrips;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyến đi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddTrip_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Open the detail window for a new trip
                var detailWindow = new QuanLyTauThuyen.Views.ChiTietChuyenDi();
                if (detailWindow.ShowDialog() == true)
                {
                    LoadUserTrips();
                    MessageBox.Show("Thêm chuyến đi mới thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditTrip_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridTrips.SelectedItem is QuanLyTauThuyen.Models.ChuyenDi selectedTrip)
            {
                // Get fresh data from database
                var trip = _dbContext.ChuyenDis
                    .Include(c => c.ConTau)
                    .Include(c => c.ThuyenTruong)
                    .Include(c => c.ChiTietChuyenDis)
                        .ThenInclude(cd => cd.ThuyenVien)
                            .ThenInclude(tv => tv.ChucVu)
                    .FirstOrDefault(c => c.IdChuyenDi == selectedTrip.IdChuyenDi);
                
                if (trip != null)
                {
                    // Using the fully qualified class name to avoid ambiguity
                    var detailWindow = new QuanLyTauThuyen.Views.ChiTietChuyenDi(trip);
                    if (detailWindow.ShowDialog() == true)
                    {
                        LoadUserTrips();
                        MessageBox.Show("Cập nhật chuyến đi thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn chuyến đi để sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteTrip_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridTrips.SelectedItem is QuanLyTauThuyen.Models.ChuyenDi selectedTrip)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa chuyến đi này?", 
                    "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Check if trip has related records - check only for PhieuThu and PhieuChi 
                        // as NhatKyKhaiThac seems to be missing from the DB context
                        bool hasRelatedRecords = _dbContext.PhieuThus.Any(pt => pt.IdChuyenDi == selectedTrip.IdChuyenDi) ||
                                                _dbContext.PhieuChis.Any(pc => pc.IdChuyenDi == selectedTrip.IdChuyenDi);
                        
                        if (hasRelatedRecords)
                        {
                            MessageBox.Show("Không thể xóa chuyến đi này vì đã có dữ liệu phiếu thu hoặc phiếu chi liên quan.", 
                                "Không thể xóa", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        
                        // Delete related crew details first
                        var crewDetails = _dbContext.ChiTietChuyenDis.Where(cd => cd.IdChuyenDi == selectedTrip.IdChuyenDi).ToList();
                        if (crewDetails.Any())
                        {
                            _dbContext.ChiTietChuyenDis.RemoveRange(crewDetails);
                        }
                        
                        // Then delete the trip
                        _dbContext.ChuyenDis.Remove(selectedTrip);
                        _dbContext.SaveChanges();
                        
                        LoadUserTrips();
                        MessageBox.Show("Xóa chuyến đi thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa chuyến đi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn chuyến đi để xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}