using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using QuanLyTauThuyen.Models;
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
                btnDanhSachPhieu.Visibility = Visibility.Collapsed;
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
                    btnDanhSachPhieu.Visibility = Visibility.Visible;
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
                    btnDanhSachPhieu.Visibility = Visibility.Visible;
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

        private void BtnStatistics_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new DanhSachNhaThuMua(), "Nhà thu mua");
        }

        private void BtnDanhSachPhieu_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new DanhSachPhieuThu(), "Danh Sách Phiếu Thu");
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

        // Handler for the Danhmuc button
        private void BtnDanhmucDoiTac_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new DanhSachNhaThuMua(), "Danh Mục và Đối Tác");
        }

        // Event handlers for the new quick access toolbar buttons
        
        private void BtnThemChuyenDi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var detailWindow = new QuanLyTauThuyen.Views.ChiTietChuyenDi();
                if (detailWindow.ShowDialog() == true)
                {
                    NavigateToPage(new DanhSachChuyenDi(), "Quản Lý Chuyến Đi");
                    MessageBox.Show("Thêm chuyến đi mới thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGhiNhatKy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Using a sample ID for now
                int idNhatKyKhaiThac = 1;
                var nhatKyWindow = new QuanLyTauThuyen.Views.NhatKyKhaiThac.ChiTietNhatKyKhaiThac(idNhatKyKhaiThac);
                if (nhatKyWindow.ShowDialog() == true)
                {
                    NavigateToPage(new QuanLyTauThuyen.Views.DanhSachNhatKyKhaiThac(), "Nhật Ký Khai Thác");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnTaoPhieuThu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var phieuThuWindow = new QuanLyTauThuyen.Views.PhieuThu.ChiTietPhieuThu();
                if (phieuThuWindow.ShowDialog() == true)
                {
                    NavigateToPage(new QuanLyTauThuyen.Views.PhieuThu.DanhSachPhieuThu(), "Danh Sách Phiếu Thu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnTaoPhieuChi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Show a message since the PhieuChi module seems to have issues
                MessageBox.Show("Chức năng tạo phiếu chi đang được hoàn thiện.", 
                    "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // When the module is ready, we can uncomment and adapt this code:
                /*
                var phieuChiWindow = new QuanLyTauThuyen.Views.PhieuChi.ChiTietPhieuChi();
                if (phieuChiWindow.ShowDialog() == true)
                {
                    NavigateToPage(new QuanLyTauThuyen.Views.PhieuChi.DanhSachPhieuChi(), "Danh Sách Phiếu Chi");
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnTimKiemChung_Click(object sender, RoutedEventArgs e)
        {
            // This could open a unified search dialog or navigate to a search page
            MessageBox.Show("Chức năng tìm kiếm chung đang được phát triển.", 
                "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
    
}