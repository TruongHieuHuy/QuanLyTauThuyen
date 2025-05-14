using System.Windows;
using System.Windows.Controls;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachTau : Page
    {
        // Renamed the method to resolve CS0111 and IDE1006  
        private void BtnLicense_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng xem giấy phép tàu sẽ được phát triển sau.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
