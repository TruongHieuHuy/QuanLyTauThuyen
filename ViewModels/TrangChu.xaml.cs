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

namespace QuanLyTauThuyen
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            mainContentFrame.Visibility = Visibility.Collapsed;
            welcomePanel.Visibility = Visibility.Visible;

            // Role-based UI control
            var roles = App.Current.Properties["CurrentUserRoles"] as List<string>;
            if (roles != null)
            {
                // Hide all by default
                btnQuanLyTau.Visibility = Visibility.Collapsed;
                btnQuanLyThuyenVien.Visibility = Visibility.Collapsed;
                btnQuanLyChuyenDi.Visibility = Visibility.Collapsed;
                btnThongKe.Visibility = Visibility.Collapsed;
                btnViTri.Visibility = Visibility.Collapsed;
                btnSystemSettings.Visibility = Visibility.Collapsed;

                // Also hide quick access buttons by default
                btnThemChuyenDi.Visibility = Visibility.Collapsed;
                btnGhiNhatKy.Visibility = Visibility.Collapsed;
                btnTaoPhieuThu.Visibility = Visibility.Collapsed;
                btnTaoPhieuChi.Visibility = Visibility.Collapsed;

                if (roles.Contains("Admin"))
                {
                    btnQuanLyTau.Visibility = Visibility.Visible;
                    btnQuanLyThuyenVien.Visibility = Visibility.Visible;
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnThongKe.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    btnSystemSettings.Visibility = Visibility.Visible;

                    // Show all quick access buttons for admin
                    btnThemChuyenDi.Visibility = Visibility.Visible;
                    btnGhiNhatKy.Visibility = Visibility.Visible;
                    btnTaoPhieuThu.Visibility = Visibility.Visible;
                    btnTaoPhieuChi.Visibility = Visibility.Visible;
                }
                else if (roles.Contains("Người Quản Lý"))
                {
                    // Quản Lý: show all management functions except system settings
                    btnQuanLyTau.Visibility = Visibility.Visible;
                    btnQuanLyThuyenVien.Visibility = Visibility.Visible;
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnThongKe.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    // btnSystemSettings remains hidden

                    // Show quick access buttons for managers except system settings
                    btnThemChuyenDi.Visibility = Visibility.Visible;
                    btnGhiNhatKy.Visibility = Visibility.Visible;
                    btnTaoPhieuThu.Visibility = Visibility.Visible;
                    btnTaoPhieuChi.Visibility = Visibility.Visible;
                }
                else if (roles.Contains("Thuyền viên"))
                {
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    btnThongKe.Visibility = Visibility.Collapsed;
                    // Other buttons remain hidden

                    // Show only relevant quick access buttons
                    btnGhiNhatKy.Visibility = Visibility.Visible;
                }
            }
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
            NavigateToPage(new DanhSachThongKe(), "Thống Kê & Báo Cáo");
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
            // Close the settings popup
            var settingsPane = FindName("settingsPane") as Popup;
            if (settingsPane != null)
            {
                settingsPane.IsOpen = false;
            }

            MessageBox.Show("Chức năng trung tâm trợ giúp đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}