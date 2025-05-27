using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.ViewModels.ThuysanPham
{
    /// <summary>
    /// Interaction logic for DanhSachSanPham.xaml
    /// </summary>
    public partial class DanhSachSanPham : Page
    {
        private readonly ContextTauCaDb _context;
        public ObservableCollection<SanPham> SanPhamList { get; set; } = new();

        public DanhSachSanPham()
        {
            InitializeComponent();
            var optionsBuilder = new DbContextOptionsBuilder<ContextTauCaDb>();
            _context = new ContextTauCaDb(optionsBuilder.Options);

            LoadSanPhamList();
            DataContext = this;
        }

        private void LoadSanPhamList()
        {
            SanPhamList.Clear();
            foreach (var item in _context.Set<SanPham>().AsNoTracking().ToList())
            {
                SanPhamList.Add(item);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var newId = SanPhamList.Count > 0 ? SanPhamList[^1].IdSanPham + 1 : 1;
            var newSanPham = new SanPham
            {
                IdSanPham = newId,
                TenSanPham = "Tên mới",
                LoaiSanPham = "",
                DonViTinhSP = "",
                MoTaSanPham = ""
            };
            SanPhamList.Add(newSanPham);
            dgSanPham.SelectedItem = newSanPham;
            dgSanPham.ScrollIntoView(newSanPham);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgSanPham.SelectedItem is SanPham selected)
            {
                dgSanPham.BeginEdit();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgSanPham.SelectedItem is SanPham selected)
            {
                if (MessageBox.Show($"Xóa '{selected.TenSanPham}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    SanPhamList.Remove(selected);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
