using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachTau : Page
    {
        // Define the dbContext field only once to avoid ambiguity
        private readonly ContextTauCaDb _dbContext;

        private ConTau _selectedBoat;

        public DanhSachTau()
        {
            InitializeComponent();
            _dbContext = App.DbContext;

            // Initialize UI and load data
            LoadBoatData();

            // Wire up button events
            btnAddBoat.Click += BtnAddBoat_Click;
            btnUpdateBoat.Click += BtnUpdateBoat_Click;
            btnDeleteBoat.Click += BtnDeleteBoat_Click;

            // Hook up selection event
            dataGridBoats.SelectionChanged += DataGridBoats_SelectionChanged;
        }

        private void LoadBoatData()
        {
            try
            {
                // Load boat data from database
                var boats = _dbContext.ConTaus.ToList();
                dataGridBoats.ItemsSource = boats;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu tàu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DataGridBoats_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridBoats.SelectedItem is ConTau selectedBoat)
            {
                _selectedBoat = selectedBoat;

                // Update form fields
                txtBoatName.Text = selectedBoat.MaSoTau;
                txtCapacity.Text = selectedBoat.CongSuatMay;
                txtType.Text = selectedBoat.TenChuTau;
            }
        }

        private void ClearFormFields()
        {
            txtBoatName.Text = string.Empty;
            txtCapacity.Text = string.Empty;
            txtType.Text = string.Empty;
            _selectedBoat = null;
        }

        private void BtnAddBoat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtBoatName.Text) ||
                    string.IsNullOrWhiteSpace(txtCapacity.Text) ||
                    string.IsNullOrWhiteSpace(txtType.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin tàu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Check if boat already exists
                if (_dbContext.ConTaus.Any(b => b.MaSoTau == txtBoatName.Text))
                {
                    MessageBox.Show("Mã số tàu đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create new boat
                var newBoat = new ConTau
                {
                    MaSoTau = txtBoatName.Text,
                    CongSuatMay = txtCapacity.Text,
                    TenChuTau = txtType.Text,
                    IdNguoiQuanLy = 1, // Default to admin or first user for now
                    CreatedAt = DateTime.Now,
                    LastModifiedAt = DateTime.Now
                };

                // Add to database
                _dbContext.ConTaus.Add(newBoat);
                _dbContext.SaveChanges();

                // Refresh data
                LoadBoatData();
                ClearFormFields();

                MessageBox.Show("Thêm tàu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm tàu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnUpdateBoat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedBoat == null)
                {
                    MessageBox.Show("Vui lòng chọn tàu cần cập nhật!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtBoatName.Text) ||
                    string.IsNullOrWhiteSpace(txtCapacity.Text) ||
                    string.IsNullOrWhiteSpace(txtType.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin tàu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Check if boat ID exists (if changing ID)
                if (txtBoatName.Text != _selectedBoat.MaSoTau &&
                    _dbContext.ConTaus.Any(b => b.MaSoTau == txtBoatName.Text))
                {
                    MessageBox.Show("Mã số tàu đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Update boat properties
                _selectedBoat.MaSoTau = txtBoatName.Text;
                _selectedBoat.CongSuatMay = txtCapacity.Text;
                _selectedBoat.TenChuTau = txtType.Text;
                _selectedBoat.LastModifiedAt = DateTime.Now;

                // Save changes
                _dbContext.SaveChanges();

                // Refresh data
                LoadBoatData();
                ClearFormFields();

                MessageBox.Show("Cập nhật tàu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật tàu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeleteBoat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedBoat == null)
                {
                    MessageBox.Show("Vui lòng chọn tàu cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Confirm deletion
                var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa tàu {_selectedBoat.MaSoTau}?",
                    "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Check for related records
                    var hasRelatedRecords = _dbContext.ChuyenDis.Any(cd => cd.IdTau == _selectedBoat.IdTau) ||
                                            _dbContext.GiayPheps.Any(gp => gp.IdTau == _selectedBoat.IdTau);

                    if (hasRelatedRecords)
                    {
                        MessageBox.Show("Không thể xóa tàu này vì có dữ liệu liên quan!\nVui lòng xóa các dữ liệu liên quan trước.",
                            "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Remove from database
                    _dbContext.ConTaus.Remove(_selectedBoat);
                    _dbContext.SaveChanges();

                    // Refresh data
                    LoadBoatData();
                    ClearFormFields();

                    MessageBox.Show("Xóa tàu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa tàu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}