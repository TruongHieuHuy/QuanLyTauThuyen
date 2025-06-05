using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.ViewModels.ThuysanPham;
using QuanLyTauThuyen.Views;
using QuanLyTauThuyen.Views.ChuyenDi;
using QuanLyTauThuyen.Views.Nha;
using QuanLyTauThuyen.Views.PhieuThu;
using QuanLyTauThuyen.Views.ThongKe;
using QuanLyTauThuyen.Views.NhatKyKhaiThac;

namespace QuanLyTauThuyen
{
    public partial class MainWindow : Window
    {
        // Add missing fields
        private List<ChuyenDi> _allTrips = new List<ChuyenDi>();
        private List<ChuyenDi> _filteredTrips = new List<ChuyenDi>();

        public MainWindow()
        {
            InitializeComponent();
            mainContentFrame.Visibility = Visibility.Collapsed;
            welcomePanel.Visibility = Visibility.Visible;

            // Role-based UI control
            var roles = App.Current.Properties["CurrentUserRoles"] as List<string>;
            if (roles != null)
            {
                btnQuanLyTau.Visibility = Visibility.Collapsed;
                btnQuanLyThuyenVien.Visibility = Visibility.Collapsed;
                btnQuanLyChuyenDi.Visibility = Visibility.Collapsed;
                btnThongKe.Visibility = Visibility.Collapsed;
                btnViTri.Visibility = Visibility.Collapsed;
                btnSystemSettings.Visibility = Visibility.Collapsed;

                bool isAdmin = roles.Exists(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase));
                bool isManager = roles.Exists(r => string.Equals(r, "Người Quản Lý", StringComparison.OrdinalIgnoreCase) || string.Equals(r, "Người quản lý", StringComparison.OrdinalIgnoreCase));
                bool isCrew = roles.Exists(r => string.Equals(r, "Thuyền Viên", StringComparison.OrdinalIgnoreCase) || string.Equals(r, "Thuyền viên", StringComparison.OrdinalIgnoreCase));

                if (isAdmin || isManager)
                {
                    btnQuanLyTau.Visibility = Visibility.Visible;
                    btnQuanLyThuyenVien.Visibility = Visibility.Visible;
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnThongKe.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    btnSystemSettings.Visibility = Visibility.Visible;
                }
                else if (isCrew)
                {
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    btnQuanLyTau.Visibility = Visibility.Collapsed;
                    btnSystemSettings.Visibility = Visibility.Collapsed;
                }
            }

            // Example: Load all trips here (replace with actual data loading)
            //_allTrips = LoadTripsFromDatabase();

            // Optionally, call LoadActiveTripsDataGrid() here if needed
        }

        private void NavigateToPage(Page page, string pageTitle)
        {
            txtPageTitle.Text = pageTitle;
            mainContentFrame.Navigate(page);

            mainContentFrame.Visibility = Visibility.Visible;
            welcomePanel.Visibility = Visibility.Collapsed;
        }

        private void BtnTrangChu_Click(object sender, RoutedEventArgs e)
        {
            mainContentFrame.Content = null;
            mainContentFrame.Visibility = Visibility.Collapsed;
            welcomePanel.Visibility = Visibility.Visible;
            txtPageTitle.Text = "Trang Chủ";
        }

        private void BtnManageBoats_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new DanhSachTau(), "Quản Lý Tàu");
        }

        private void BtnManageCrewmembers_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new DanhSachThuyenVien(), "Quản Lý Thuyền Viên");
        }

        private void BtnManageTrips_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new DanhSachChuyenDi(), "Quản Lý Chuyến Đi");
        }

        private void BtnDanhmucDoiTac_Click(object sender, RoutedEventArgs e)
        {
            var contextMenu = new ContextMenu();

            var menuNhaThuMua = new MenuItem { Header = "Nhà Thu Mua" };
            menuNhaThuMua.Click += (s, args) =>
            {
                NavigateToPage(new DanhSachNhaThuMua(), "Nhà Thu Mua");
            };

            var menuNhaCungCap = new MenuItem { Header = "Nhà Cung Cấp" };
            menuNhaCungCap.Click += (s, args) =>
            {
                NavigateToPage(new DanhSachNhaCungCap(), "Nhà Cung Cấp");
            };

            var menuKhachHang = new MenuItem { Header = "Danh Sách Thủy Sản" };
            menuKhachHang.Click += (s, args) =>
            {
                NavigateToPage(new DanhSachThuySan(), "Danh Sách Thủy Sản");
            };

            var menuDoiTacKhac = new MenuItem { Header = "Danh Sách Sản Phẩm" };
            menuDoiTacKhac.Click += (s, args) =>
            {
                NavigateToPage(new DanhSachSanPham(), "Sản Phẩm");
            };

            contextMenu.Items.Add(menuNhaThuMua);
            contextMenu.Items.Add(menuNhaCungCap);
            contextMenu.Items.Add(menuKhachHang);
            contextMenu.Items.Add(menuDoiTacKhac);

            if (sender is FrameworkElement fe)
            {
                contextMenu.PlacementTarget = fe;
                contextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
                contextMenu.IsOpen = true;
            }
        }

        private void btnThongKe_click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new ThongKeTongHop(), "Thống Kê & Báo Cáo");
        }

        private void BtnViTri_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new Views.ViTri.ViTriTau(), "Vị Trí Tàu & Thông Tin Thời Tiết");
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                View.Login loginWindow = new View.Login();
                loginWindow.Show();
                this.Close();
            }
        }

        private void BtnToggleSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsPane = FindName("settingsPane") as Popup;
            if (settingsPane != null)
            {
                settingsPane.IsOpen = !settingsPane.IsOpen;
            }
        }

        private void BtnUserProfile_Click(object sender, RoutedEventArgs e)
        {
            var settingsPane = FindName("settingsPane") as Popup;
            if (settingsPane != null)
            {
                settingsPane.IsOpen = false;
            }

            MessageBox.Show("Chức năng hồ sơ người dùng đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSystemSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsPane = FindName("settingsPane") as Popup;
            if (settingsPane != null)
            {
                settingsPane.IsOpen = false;
            }

            MessageBox.Show("Chức năng tùy chỉnh hệ thống đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnHelpCenter_Click(object sender, RoutedEventArgs e)
        {
            var settingsPane = FindName("settingsPane") as Popup;
            if (settingsPane != null)
            {
                settingsPane.IsOpen = false;
            }

            MessageBox.Show("Chức năng trung tâm trợ giúp đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnThemChuyenDi_Click(object sender, RoutedEventArgs e)
        {
            var addTripWindow = new QuanLyTauThuyen.Views.ChiTietChuyenDi();
            addTripWindow.Owner = this;
            addTripWindow.ShowDialog();
        }

        private void BtnThemPhieuThu_Click(object sender, RoutedEventArgs e)
        {
            var addPhieuThuWindow = new QuanLyTauThuyen.Views.PhieuThu.ChiTietPhieuThu();
            addPhieuThuWindow.Owner = this;
            addPhieuThuWindow.ShowDialog();
        }

        private void BtnThemPhieuChi_Click(object sender, RoutedEventArgs e)
        {
            var addPhieuChiWindow = new QuanLyTauThuyen.Views.ChiTietPhieuChi();
            addPhieuChiWindow.Owner = this;
            addPhieuChiWindow.ShowDialog();
        }

        private void BtnThemNhatKyKhaiThac_Click(object sender, RoutedEventArgs e)
        {
            var addNhatKyWindow = new QuanLyTauThuyen.Views.NhatKyKhaiThac.ChiTietNhatKyKhaiThac(new QuanLyTauThuyen.Models.ChuyenDi());
            addNhatKyWindow.Owner = this;
            addNhatKyWindow.ShowDialog();
        }

        // Enhanced: Add async data loading, show only active trips, and handle empty data gracefully
        private async void DataGridActiveTrips_Loaded(object sender, RoutedEventArgs e)
        {
            // Get current user id
            int currentUserId = (int)(App.Current.Properties["CurrentUserId"] ?? 0);

            // Async load trips if not loaded yet (simulate async DB call)
            if (_allTrips == null || _allTrips.Count == 0)
            {
                // TODO: Replace with actual async DB call
                await Task.Run(() =>
                {
                    // Simulate data loading delay
                    System.Threading.Thread.Sleep(200);
                    // _allTrips = LoadTripsFromDatabase(); // Replace with real data source
                });
            }

            // Filter trips: only those belonging to current user and are active
            _filteredTrips = _allTrips
                .Where(trip =>
                    trip.ConTau != null &&
                    trip.ConTau.IdNguoiDung == currentUserId &&
                    !string.IsNullOrWhiteSpace(trip.TrangThaiChuyenDi) &&
                    trip.TrangThaiChuyenDi.Equals("Đang hoạt động", StringComparison.OrdinalIgnoreCase)
                )
                .ToList();

            // Project to DataGrid display model
            var displayList = _filteredTrips.Select(trip => new
            {
                IdChuyenDi = trip.IdChuyenDi,
                SoDangKy = trip.ConTau?.SoDangKy ?? "",
                ThuyenTruong = trip.ThuyenTruong?.HoTenThuyenVien ?? "",
                CangXuatBen = trip.CangXuatBen ?? "",
                NgayXuatBen = trip.NgayXuatBen?.ToString("dd/MM/yyyy") ?? "",
                TrangThaiChuyenDi = trip.TrangThaiChuyenDi
            }).ToList();

            dataGridActiveTrips.ItemsSource = displayList;

            // Optionally show a message if no active trips
            if (displayList.Count == 0)
            {
                // You can use a label or status bar in your UI to show this message
                // Example: lblNoActiveTrips.Visibility = Visibility.Visible;
            }
        }

    }
}