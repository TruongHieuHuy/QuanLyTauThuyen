using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Views.PhieuThu;
using QuanLyTauThuyen.Views;
using QuanLyTauThuyen.Views.NhatKyKhaiThac;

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

            // Set up main function button event handlers
            btnAddLog.Click += btnAddLog_Click;
            btnAddReceipt.Click += btnAddReceipt_Click;
            btnAddExpense.Click += btnAddExpense_Click;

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
                    .Where(c => c.ConTau != null && c.ConTau.IdNguoiDung == currentUserId)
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
                var trip = _dbContext.ChuyenDis
                    .Include(c => c.ConTau)
                    .Include(c => c.ThuyenTruong)
                    .Include(c => c.ChiTietChuyenDis)
                        .ThenInclude(cd => cd.ThuyenVien)
                            .ThenInclude(tv => tv.ChucVu)
                    .FirstOrDefault(c => c.IdChuyenDi == selectedTrip.IdChuyenDi);

                if (trip != null)
                {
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

        // Main function button handlers
        private void btnAddLog_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridTrips.SelectedItem is QuanLyTauThuyen.Models.ChuyenDi selectedTrip)
            {
                try
                {
                    // Check if the trip status allows adding a fishing log
                    if (selectedTrip.TrangThaiChuyenDi != "Đang đi" && selectedTrip.TrangThaiChuyenDi != "Đã hoàn thành")
                    {
                        MessageBox.Show("Chỉ có thể thêm nhật ký khai thác cho chuyến đi đang diễn ra hoặc đã hoàn thành.",
                            "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    // Check if there's already a fishing log for this trip
                    var existingLog = _dbContext.Set<Models.NhatKyKhaiThac>()
                        .Where(nk => nk.IdChuyenDi == selectedTrip.IdChuyenDi)
                        .FirstOrDefault();

                    if (existingLog != null)
                    {
                        var result = MessageBox.Show(
                            "Đã tồn tại nhật ký khai thác cho chuyến đi này. Bạn có muốn xem chi tiết không?",
                            "Thông báo", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            // ChiTietNhatKyKhaiThac is a Window, so open it directly
                            var logDetailWindow = new QuanLyTauThuyen.Views.NhatKyKhaiThac.ChiTietNhatKyKhaiThac(existingLog.IdNhatKyKhaiThac);
                            logDetailWindow.Owner = Window.GetWindow(this);
                            logDetailWindow.ShowDialog();
                        }
                    }
                    else
                    {
                        // Open DanhSachNhatKyKhaiThac as a new window and pass the selected trip
                        var logWindow = new Window
                        {
                            Title = "Nhật Ký Khai Thác",
                            Content = new DanhSachNhatKyKhaiThac { DataContext = selectedTrip },
                            Width = 1000,
                            Height = 700,
                            WindowStartupLocation = WindowStartupLocation.CenterScreen,
                            Owner = Window.GetWindow(this)
                        };
                        logWindow.ShowDialog();
                        LoadUserTrips();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi mở nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một chuyến đi trước khi thêm nhật ký khai thác.",
                    "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAddReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridTrips.SelectedItem is QuanLyTauThuyen.Models.ChuyenDi selectedTrip)
            {
                try
                {
                    var receiptWindow = new DanhSachPhieuThu();
                    
                    // Configure window properties
                    receiptWindow.Owner = Window.GetWindow(this);
                    receiptWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    
                    if (receiptWindow.cmbTrip != null && receiptWindow.cmbTrip.Items.Count > 0)
                    {
                        foreach (var item in receiptWindow.cmbTrip.Items)
                        {
                            if (item is Models.ChuyenDi trip && trip.IdChuyenDi == selectedTrip.IdChuyenDi)
                            {
                                receiptWindow.cmbTrip.SelectedItem = item;
                                break;
                            }
                        }
                    }
                    
                    receiptWindow.ShowDialog();
                    LoadUserTrips();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi mở trang phiếu thu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một chuyến đi trước khi xem phiếu thu.",
                    "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnAddExpense_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridTrips.SelectedItem is QuanLyTauThuyen.Models.ChuyenDi selectedTrip)
            {
                try
                {
                    var expenseWindow = new DanhSachPhieuChi();
                    
                    expenseWindow.Owner = Window.GetWindow(this);
                    expenseWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    
                    if (expenseWindow.cmbTrip != null && expenseWindow.cmbTrip.Items.Count > 0)
                    {
                        foreach (var item in expenseWindow.cmbTrip.Items)
                        {
                            if (item is Models.ChuyenDi trip && trip.IdChuyenDi == selectedTrip.IdChuyenDi)
                            {
                                expenseWindow.cmbTrip.SelectedItem = item;
                                break;
                            }
                        }
                    }
                    
                    expenseWindow.ShowDialog();
                    LoadUserTrips();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi mở trang phiếu chi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một chuyến đi trước khi xem phiếu chi.",
                    "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}