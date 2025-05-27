using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.ViewModels.ThuysanPham
{
    public partial class DanhSachThuySan : Page
    {
        private readonly ContextTauCaDb _context;
        public ObservableCollection<ThuySan> ThuySanList { get; set; } = new();

        public DanhSachThuySan()
        {
            InitializeComponent();
            var optionsBuilder = new DbContextOptionsBuilder<ContextTauCaDb>();
            _context = new ContextTauCaDb(optionsBuilder.Options);

            LoadThuySanList();
            DataContext = this;
        }

        private void LoadThuySanList()
        {
            ThuySanList.Clear();
            foreach (var item in _context.Set<ThuySan>().AsNoTracking().ToList())
            {
                ThuySanList.Add(item);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var newId = ThuySanList.Count > 0 ? ThuySanList[^1].IdThuySan + 1 : 1;
            var newThuySan = new ThuySan { IdThuySan = newId, TenThuySan = "Tên mới", MoTaThuySan = "" };
            ThuySanList.Add(newThuySan);
            dgThuySan.SelectedItem = newThuySan;
            dgThuySan.ScrollIntoView(newThuySan);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgThuySan.SelectedItem is ThuySan selected)
            {
                dgThuySan.BeginEdit();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgThuySan.SelectedItem is ThuySan selected)
            {
                if (MessageBox.Show($"Xóa '{selected.TenThuySan}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    ThuySanList.Remove(selected);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}