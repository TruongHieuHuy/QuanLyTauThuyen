using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Views;

namespace QuanLyTauThuyen
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Hide the Frame initially and show welcome screen
            mainContentFrame.Visibility = Visibility.Collapsed;
            welcomePanel.Visibility = Visibility.Visible;
        }

        // Helper method to update the UI when navigating
        private void NavigateToPage(Page page, string pageTitle)
        {
            // Update the page title
            txtPageTitle.Text = pageTitle;

            // Navigate to the page in the content frame
            mainContentFrame.Navigate(page);

            // Show the frame and hide welcome panel
            mainContentFrame.Visibility = Visibility.Visible;
            welcomePanel.Visibility = Visibility.Collapsed;
        }

        private void BtnTrangChu_Click(object sender, RoutedEventArgs e)
        {
            // Return to welcome screen
            mainContentFrame.Content = null;
            mainContentFrame.Visibility = Visibility.Collapsed;
            welcomePanel.Visibility = Visibility.Visible;
            txtPageTitle.Text = "Trang Chủ";
        }

        private void BtnManageBoats_Click(object sender, RoutedEventArgs e)
        {
            //Navigate to the DanhSachTau
            // This one is already a Page, so we can use our navigation method
            NavigateToPage(new DanhSachTau(), "Quản Lý Tàu");
        }

        private void BtnManageCrewmembers_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new pageCrewmember(), "Quản Lý Thuyền Viên");
        }

        private void BtnManageTrips_Click(object sender, RoutedEventArgs e) => NavigateToPage(new DanhSachChuyenDi(), "Quản Lý Chuyến Đi");

        private void BtnLicenses_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Quản Lý Giấy Phép đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnStatistics_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Thống Kê đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDanhSachPhieu_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Danh Sách Phiếu đang được phát triển.",
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            // Implement logout logic - for now just ask for confirmation
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Here you would clear session data, etc.

                // Return to login screen
                View.Login loginWindow = new View.Login();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}