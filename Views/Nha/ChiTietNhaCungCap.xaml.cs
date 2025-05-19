using QuanLyTauThuyen.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLyTauThuyen.Views.Nha
{
    /// <summary>
    /// Interaction logic for ChiTietNhaCungCap.xaml
    /// </summary>
    public partial class ChiTietNhaCungCap : Page
    {
        private int _currentUserId;
        public readonly ContextTauCaDb _contextdb; 

        // Add a constructor that takes 1 argument
        public ChiTietNhaCungCap(int currentUserId)
        {
            _currentUserId = currentUserId;
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Example: Assume you have TextBoxes named txtTenNhaCungCap, txtDiaChi, txtSoDienThoai
            string tenNhaCungCap = txtTenNhaCungCap.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenNhaCungCap))
            {
                MessageBox.Show("Tên nhà cung cấp không được để trống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Replace with your actual data access logic
                var nhaCungCap = new NhaCungCap
                {
                    Ten = tenNhaCungCap,
                    DiaChi = diaChi,
                    SoDienThoai = soDienThoai,
                    CreatedBy = _currentUserId,
                    CreatedAt = DateTime.Now
                };

                // Example: Add to database (replace with your actual context/repository)
                using (var context = new AppDbContext())
                {
                    context.NhaCungCaps.Add(nhaCungCap);
                    context.SaveChanges();
                }

                MessageBox.Show("Thêm nhà cung cấp thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                // Optionally, navigate back or clear form
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi lưu nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
