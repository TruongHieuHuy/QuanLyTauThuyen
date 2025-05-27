using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyTauThuyen.Views
{
    /// <summary>
    /// Interaction logic for Tranghientai.xaml
    /// </summary>
    public partial class Tranghientai : Page
    {
        private readonly ContextTauCaDb _dbContext;

        public Tranghientai()
        {
            InitializeComponent();
            _dbContext = App.DbContext ?? new ContextTauCaDb(new DbContextOptions<ContextTauCaDb>());

            // Set up event handlers for quick action buttons
            btnThemChuyenDi.Click += BtnThemChuyenDi_Click;
            btnThemPhieuThu.Click += BtnThemPhieuThu_Click;
            btnThemPhieuChi.Click += BtnThemPhieuChi_Click;
            btnThemNhatKy.Click += BtnThemNhatKy_Click;

            // Load active trips when the page loads
            this.Loaded += Tranghientai_Loaded;
        }

        private void Tranghientai_Loaded(object sender, RoutedEventArgs e)
        {
            LoadActiveTrips();
        }

        private void LoadActiveTrips()
        {
            try
            {
                // Get current date
                DateTime today = DateTime.Today;

                // Load all active trips (trips that have started but not yet completed)
                var activeTrips = _dbContext.ChuyenDis
                    .Include(c => c.ConTau)
                    .Include(c => c.ThuyenTruong)
                    .Where(c => c.NgayXuatBen.HasValue && c.NgayXuatBen.Value.Date <= today &&
                               (!c.NgayCapBen.HasValue || c.NgayCapBen.Value.Date >= today))
                    .OrderByDescending(c => c.NgayXuatBen)
                    .ToList();

                // Update trip status
                foreach (var trip in activeTrips)
                {
                    trip.TrangThaiChuyenDi = "Đang đi";
                }

                // Bind to the ListView
                lvActiveTrips.ItemsSource = activeTrips;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyến đi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Quick action button event handlers
        private void BtnThemChuyenDi_Click(object sender, RoutedEventArgs e)
        {
            // Open the window to add a new trip
            // Code for opening the add trip window will be implemented later
            MessageBox.Show("Chức năng Thêm chuyến đi sẽ được triển khai sau.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnThemPhieuThu_Click(object sender, RoutedEventArgs e)
        {
            // Open the window to add a new revenue receipt
            // Code for opening the add revenue receipt window will be implemented later
            MessageBox.Show("Chức năng Thêm phiếu thu sẽ được triển khai sau.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnThemPhieuChi_Click(object sender, RoutedEventArgs e)
        {
            // Open the window to add a new expense receipt
            // Code for opening the add expense receipt window will be implemented later
            MessageBox.Show("Chức năng Thêm phiếu chi sẽ được triển khai sau.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnThemNhatKy_Click(object sender, RoutedEventArgs e)
        {
            // Open the window to add a new log
            // Code for opening the add log window will be implemented later
            MessageBox.Show("Chức năng Thêm nhật ký sẽ được triển khai sau.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Item action button event handlers
        private void ChiTietButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int tripId = Convert.ToInt32(button.Tag);

            // Open the trip details window with the selected trip ID
            // Code for opening the trip details window will be implemented later
            MessageBox.Show($"Xem chi tiết chuyến đi có ID: {tripId}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void NhatKyButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int tripId = Convert.ToInt32(button.Tag);

            // Open the trip log window with the selected trip ID
            // Code for opening the trip log window will be implemented later
            MessageBox.Show($"Xem nhật ký chuyến đi có ID: {tripId}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    // Add these converters to App.xaml or to a resource dictionary
    public class StatusToColorConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string status = value as string;
            switch (status)
            {
                case "Đang đi":
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                case "Sẵn sàng đi":
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                case "Đã hoàn thành":
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#757575"));
                default:
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class CountToVisibilityConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is int count)
            {
                return count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}