using System;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.Nha
{
    public partial class ThemNhaThuMua : Page
    {
        private readonly ContextTauCaDb _context;
        private Models.NhaThuMua _nhaThuMua;
        private bool _isEditMode = false;

        // Event for notifying the parent window when save is completed
        public event EventHandler<bool> SaveCompleted;
        
        // Event for notifying the parent window when cancel is requested
        public event EventHandler CancelRequested;

        // Constructor for Add mode
        public ThemNhaThuMua()
        {
            InitializeComponent();
            _context = new ContextTauCaDb();
            _nhaThuMua = new Models.NhaThuMua();
            
            // Wire up event handlers
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        // Constructor for Edit mode
        public ThemNhaThuMua(Models.NhaThuMua nhaThuMua)
        {
            InitializeComponent();
            _context = new ContextTauCaDb();
            _nhaThuMua = nhaThuMua;
            _isEditMode = true;
            
            // Wire up event handlers
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            
            // Load data into form
            LoadData();
        }

        private void LoadData()
        {
            // If in edit mode, populate form fields
            if (_isEditMode && _nhaThuMua != null)
            {
                txtIdNTM.Text = _nhaThuMua.IdNTM.ToString();
                txtTenNTM.Text = _nhaThuMua.TenNTM;
                txtSDT.Text = _nhaThuMua.SDT;
                txtDiaChi.Text = _nhaThuMua.DiaChi;
                txtGhiChu.Text = _nhaThuMua.GhiChu;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(txtTenNTM.Text))
                {
                    errorTenNTM.Text = "Tên nhà thu mua là bắt buộc!";
                    errorTenNTM.Visibility = Visibility.Visible;
                    txtTenNTM.Focus();
                    return;
                }

                errorTenNTM.Visibility = Visibility.Collapsed;

                // Update entity with form values
                _nhaThuMua.TenNTM = txtTenNTM.Text.Trim();
                _nhaThuMua.SDT = txtSDT.Text.Trim();
                _nhaThuMua.DiaChi = txtDiaChi.Text.Trim();
                _nhaThuMua.GhiChu = txtGhiChu.Text.Trim();
                _nhaThuMua.LastModifiedAt = DateTime.UtcNow;

                if (_isEditMode)
                {
                    // Update existing entity
                    _context.NhaThuMuas.Update(_nhaThuMua);
                    _context.SaveChanges();
                    MessageBox.Show("Cập nhật nhà thu mua thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Create new entity
                    _nhaThuMua.CreatedAt = DateTime.UtcNow;
                    _context.NhaThuMuas.Add(_nhaThuMua);
                    _context.SaveChanges();
                    MessageBox.Show("Thêm nhà thu mua thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Notify the parent that save was successful
                SaveCompleted?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Notify the parent that save failed
                SaveCompleted?.Invoke(this, false);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Notify the parent that cancel was requested
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}