using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Views.Nha;

namespace QuanLyTauThuyen.Views
{
    public partial class NhaThuMua : Window
    {
        private readonly ContextTauCaDb _context;

        public NhaThuMua()
        {
            InitializeComponent();
            _context = new ContextTauCaDb();
            LoadData();

            // Wire up event handlers
            btnAdd.Click += BtnAdd_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnClose.Click += BtnClose_Click;
            btnSearch.Click += BtnSearch_Click;
            dgNhaThuMua.SelectionChanged += DgNhaThuMua_SelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                var nhaThuMuas = _context.NhaThuMuas.ToList();
                dgNhaThuMua.ItemsSource = nhaThuMuas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var themNhaThuMua = new ThemNhaThuMua();
            var window = new Window
            {
                Title = "Thêm Nhà Thu Mua",
                Content = themNhaThuMua,
                Width = 500,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            themNhaThuMua.SaveCompleted += (s, success) =>
            {
                if (success)
                {
                    LoadData();
                    window.Close();
                }
            };

            themNhaThuMua.CancelRequested += (s, args) =>
            {
                window.Close();
            };

            window.ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int idNTM)
            {
                var nhaThuMua = _context.NhaThuMuas.FirstOrDefault(n => n.IdNTM == idNTM);
                if (nhaThuMua != null)
                {
                    var themNhaThuMua = new ThemNhaThuMua(nhaThuMua);
                    var window = new Window
                    {
                        Title = "Sửa Nhà Thu Mua",
                        Content = themNhaThuMua,
                        Width = 500,
                        Height = 500,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        ResizeMode = ResizeMode.NoResize
                    };

                    themNhaThuMua.SaveCompleted += (s, success) =>
                    {
                        if (success)
                        {
                            LoadData();
                            window.Close();
                        }
                    };

                    themNhaThuMua.CancelRequested += (s, args) =>
                    {
                        window.Close();
                    };

                    window.ShowDialog();
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int idNTM)
            {
                var nhaThuMua = _context.NhaThuMuas.FirstOrDefault(n => n.IdNTM == idNTM);
                if (nhaThuMua != null)
                {
                    var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhà thu mua '{nhaThuMua.TenNTM}'?", 
                        "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            // Check if the buyer has related receipts
                            var hasRelatedReceipts = _context.PhieuThus.Any(pt => pt.IdNTM == idNTM);
                            if (hasRelatedReceipts)
                            {
                                MessageBox.Show("Không thể xóa nhà thu mua này vì đã có phiếu thu liên quan!", 
                                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }

                            _context.NhaThuMuas.Remove(nhaThuMua);
                            _context.SaveChanges();
                            LoadData();
                            MessageBox.Show("Xóa nhà thu mua thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchNhaThuMua();
        }

        private void SearchNhaThuMua()
        {
            string searchText = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                LoadData();
                return;
            }

            try
            {
                var results = _context.NhaThuMuas
                    .Where(n => n.TenNTM.ToLower().Contains(searchText) || 
                                (n.SDT != null && n.SDT.Contains(searchText)) || 
                                (n.DiaChi != null && n.DiaChi.ToLower().Contains(searchText)))
                    .ToList();

                dgNhaThuMua.ItemsSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgNhaThuMua_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Attach event handlers for Edit and Delete buttons in the DataGrid
            if (e.AddedItems.Count > 0 && e.AddedItems[0] is Models.NhaThuMua)
            {
                // Find the container for the selected item
                var row = dgNhaThuMua.ItemContainerGenerator.ContainerFromItem(e.AddedItems[0]) as DataGridRow;
                if (row != null)
                {
                    // Find the Edit and Delete buttons in the row
                    Button btnEdit = FindVisualChild<Button>(row, "btnEdit");
                    Button btnDelete = FindVisualChild<Button>(row, "btnDelete");

                    // Wire up event handlers
                    if (btnEdit != null)
                        btnEdit.Click += BtnEdit_Click;
                    
                    if (btnDelete != null)
                        btnDelete.Click += BtnDelete_Click;
                }
            }
        }

        // Helper method to find child elements by name
        private T FindVisualChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                
                if (child is T childType && child is FrameworkElement fe && fe.Name == childName)
                    return childType;

                var childOfChild = FindVisualChild<T>(child, childName);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }
    }
}