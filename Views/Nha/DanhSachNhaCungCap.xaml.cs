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
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.Nha
{
    public partial class DanhSachNhaCungCap : Page
    {
        private readonly ContextTauCaDb _dbContext;

        public DanhSachNhaCungCap()
        {
            _dbContext = App.DbContext ?? throw new InvalidOperationException("DbContext is not initialized");
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var data = _dbContext.NhaCungCaps
                .Where(ncc => ncc.IdNguoiDung == App.CurrentUserId)
                .ToList();
            dgNhaCungCap.ItemsSource = data;
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();
            var filteredData = _dbContext.NhaCungCaps
                .Where(ncc => ncc.IdNguoiDung == App.CurrentUserId &&
                             (ncc.TenNCC.ToLower().Contains(searchText) ||
                              (ncc.SDTNCC != null && ncc.SDTNCC.ToLower().Contains(searchText)) ||
                              (ncc.DiaChiNCC != null && ncc.DiaChiNCC.ToLower().Contains(searchText))))
                .ToList();
            dgNhaCungCap.ItemsSource = filteredData;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaCungCap.SelectedItem is QuanLyTauThuyen.Models.NhaCungCap selectedSupplier)
            {
                selectedSupplier.TenNCC = "Updated Name"; // Example update
                _dbContext.SaveChanges();
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaCungCap.SelectedItem is QuanLyTauThuyen.Models.NhaCungCap selectedSupplier)
            {
                _dbContext.NhaCungCaps.Remove(selectedSupplier);
                _dbContext.SaveChanges();
                LoadData();
            }
        }

        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (dgNhaCungCap.SelectedItem is QuanLyTauThuyen.Models.NhaCungCap selectedSupplier)
            {
                MessageBox.Show($"Details:\nName: {selectedSupplier.TenNCC}\nPhone: {selectedSupplier.SDTNCC}\nAddress: {selectedSupplier.DiaChiNCC}");
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            // Close the page or navigate back
            NavigationService?.GoBack();
        }

        private void btnAdd_Click_1(object sender, RoutedEventArgs e)
        {
            // Navigate to ChiTietNhaCungCap page with current user id
            var chiTietPage = new ChiTietNhaCungCap(App.CurrentUserId);
            NavigationService?.Navigate(chiTietPage);
        }
    }
}
