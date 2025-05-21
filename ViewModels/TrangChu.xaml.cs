using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Views;
using QuanLyTauThuyen.Views.ChuyenDi;
using QuanLyTauThuyen.Views.Nha;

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
                btnDanhSachPhieu.Visibility = Visibility.Collapsed;
                btnViTri.Visibility = Visibility.Collapsed;
                btnSystemSettings.Visibility = Visibility.Collapsed;

                if (roles.Contains("Admin"))
                {
                    btnQuanLyTau.Visibility = Visibility.Visible;
                    btnQuanLyThuyenVien.Visibility = Visibility.Visible;
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnThongKe.Visibility = Visibility.Visible;
                    btnDanhSachPhieu.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    btnSystemSettings.Visibility = Visibility.Visible;
                }
                else if (roles.Contains("Người Quản Lý"))
                {
                    // Quản Lý: show all management functions except system settings
                    btnQuanLyTau.Visibility = Visibility.Visible;
                    btnQuanLyThuyenVien.Visibility = Visibility.Visible;
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnThongKe.Visibility = Visibility.Visible;
                    btnDanhSachPhieu.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    // btnSystemSettings remains hidden
                }
                else if (roles.Contains("Thuyền viên"))
                {
                    btnQuanLyChuyenDi.Visibility = Visibility.Visible;
                    btnViTri.Visibility = Visibility.Visible;
                    btnThongKe.Visibility = Visibility.Collapsed;
                    // Other buttons remain hidden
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

        private void BtnStatistics_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new DanhSachNhaThuMua(), "Nhà thu mua");
        }

        private void BtnDanhSachPhieu_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Danh Sách Phiếu đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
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
            // Close the settings popup
            var settingsPane = FindName("settingsPane") as Popup;
            if (settingsPane != null)
            {
                settingsPane.IsOpen = false;
            }
            
            // Navigate to user profile page or show dialog
            MessageBox.Show("Chức năng hồ sơ người dùng đang được phát triển.", 
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSystemSettings_Click(object sender, RoutedEventArgs e)
        {
            // Close the settings popup
            var settingsPane = FindName("settingsPane") as Popup;
            if (settingsPane != null)
            {
                settingsPane.IsOpen = false;
            }
            
            // Navigate to system settings page or show dialog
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
            
            // Navigate to help center page or show dialog
            MessageBox.Show("Chức năng trung tâm trợ giúp đang được phát triển.", 
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
    
}