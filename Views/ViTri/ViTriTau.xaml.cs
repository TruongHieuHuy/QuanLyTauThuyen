using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.IO;

namespace QuanLyTauThuyen.Views.ViTri
{
    /// <summary>
    /// Interaction logic for ViTriTau.xaml
    /// </summary>
    public partial class ViTriTau : Page
    {
        private DispatcherTimer _demoUpdateTimer;
        private readonly Random _random = new Random();

        public ViTriTau()
        {
            InitializeComponent();
            Loaded += ViTriTau_Loaded;
        }

        private void ViTriTau_Loaded(object sender, RoutedEventArgs e)
        {
            // Demo data setup
            SetupDemo();
            
            // Start demo update timer
            _demoUpdateTimer = new DispatcherTimer();
            _demoUpdateTimer.Interval = TimeSpan.FromSeconds(3);
            _demoUpdateTimer.Tick += DemoUpdateTimer_Tick;
            _demoUpdateTimer.Start();
        }
        
        private void SetupDemo()
        {
            // Demo boat selection
            cboSelectBoat.Items.Clear();
            cboSelectBoat.Items.Add("Tàu Demo 01");
            cboSelectBoat.Items.Add("Tàu Demo 02");
            cboSelectBoat.Items.Add("Tàu Demo 03");
            cboSelectBoat.SelectedIndex = 0;
            
            // Set today's date
            dpDate.SelectedDate = DateTime.Today;
            
            // Generate demo data
            UpdateDemoData();
        }
        
        private void UpdateDemoData()
        {
            // Update weather information with random demo data
            txtTemperature.Text = $"{25 + _random.Next(10)}°C";
            string[] windDirections = { "Bắc", "Đông Bắc", "Đông", "Đông Nam", "Nam", "Tây Nam", "Tây", "Tây Bắc" };
            txtWind.Text = $"{10 + _random.Next(30)} km/h {windDirections[_random.Next(windDirections.Length)]}";
            txtWaves.Text = $"{1 + _random.Next(4) + Math.Round(_random.NextDouble(), 1)} m";
            txtPressure.Text = $"{1000 + _random.Next(20)} hPa";
            txtHumidity.Text = $"{60 + _random.Next(30)}%";
            
            // Update boat position information
            string boatName = cboSelectBoat.SelectedItem?.ToString() ?? "Tàu Demo";
            txtBoatName.Text = boatName;
            
            // Generate random coordinates around Hà Tiên, Ba Hòn (approximate: 9.8-10.2N, 104.4-104.7E)
            double latitude = 9.8 + (_random.NextDouble() * 0.4);    // 9.8 <= lat < 10.2
            double longitude = 104.4 + (_random.NextDouble() * 0.3); // 104.4 <= lon < 104.7
            
            txtLatitude.Text = latitude.ToString("F6");
            txtLongitude.Text = longitude.ToString("F6");
            txtSpeed.Text = $"{5 + _random.Next(20)} km/h";
            txtLastUpdate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            
            // Add to position history
            lstPositionHistory.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}: ({latitude:F2}, {longitude:F2})");
            
            // Keep history list to a reasonable size
            if (lstPositionHistory.Items.Count > 10)
            {
                lstPositionHistory.Items.RemoveAt(lstPositionHistory.Items.Count - 1);
            }
            
            // Update map (placeholder)
            txtLoading.Text = $"Bản đồ đang hiển thị vị trí: ({latitude:F6}, {longitude:F6}) - Vùng biển Hà Tiên, Ba Hòn";
        }
        
        private void DemoUpdateTimer_Tick(object sender, EventArgs e)
        {
            // Update demo data periodically
            UpdateDemoData();
        }
        
        #region Event Handlers
        
        private void CboSelectBoat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDemoData();
        }
        
        private void DpDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDemoData();
        }
        
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            UpdateDemoData();
            MessageBox.Show("Đã làm mới dữ liệu!", "Demo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        private void BtnExportData_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Tính năng xuất dữ liệu đang trong quá trình phát triển!", "Demo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        private void BtnSendAlert_Click(object sender, RoutedEventArgs e)
        {
            string boatName = cboSelectBoat.SelectedItem?.ToString() ?? "Tàu Demo";
            MessageBox.Show($"Đã gửi cảnh báo thời tiết đến {boatName}.\n\nCảnh báo: Gió mạnh và sóng cao trong khu vực này. Đề nghị thận trọng.", 
                "Demo - Gửi cảnh báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        #endregion
    }
}