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
using System.Windows.Shapes;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;            
using System.Security.Cryptography;

namespace QuanLyTauThuyen.View
{
    public partial class DangKy : Window
    {
        private readonly ContextTauCaDb _dbContext;
        private static List<VaiTro> _cachedRoles;
        private readonly ThuyenVien? _thuyenVien;
        private readonly int _nguoiQuanLyId;

        public DangKy()
        {
            InitializeComponent();
            _dbContext = App.DbContext;

            LoadRoles();

            var createButton = this.FindName("btnCreate") as Button ?? this.FindName("btnTao") as Button;
            if (_dbContext == null)
            {
                MessageBox.Show("Database context is not initialized.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (createButton == null)
            {
                var buttons = FindVisualChildren<Button>(this);
                createButton = buttons.FirstOrDefault(b => b.Content?.ToString() == "Tạo");
            }

            var backButton = this.FindName("btnBack") as Button ?? this.FindName("btnTroVe") as Button;
            if (backButton == null)
            {
                var buttons = FindVisualChildren<Button>(this);
                backButton = buttons.FirstOrDefault(b => b.Content?.ToString() == "Trở về");
            }

            if (createButton != null)
            {
                createButton.Click -= BtnCreate_Click;
                createButton.Click += BtnCreate_Click;
            }

            if (backButton != null)
            {
                backButton.Click -= BtnBack_Click;
                backButton.Click += BtnBack_Click;
            }
        }

        public DangKy(ThuyenVien thuyenVien, int nguoiQuanLyId)
        {
            InitializeComponent();
            _dbContext = App.DbContext;
            _thuyenVien = thuyenVien;
            _nguoiQuanLyId = nguoiQuanLyId;
            // Chỉ lấy vai trò thuyền viên
            var thuyenVienRole = _dbContext.VaiTros.FirstOrDefault(v => v.TenVaiTro.ToLower().Contains("thuyền viên"));
            if (thuyenVienRole != null)
            {
                comboBoxRoles.ItemsSource = new List<VaiTro> { thuyenVienRole };
                comboBoxRoles.SelectedItem = thuyenVienRole;
                comboBoxRoles.IsEnabled = false;
            }
            else
            {
                comboBoxRoles.ItemsSource = new List<VaiTro>();
                MessageBox.Show("Không tìm thấy vai trò thuyền viên trong hệ thống!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            // Đổi tiêu đề hoặc label nếu muốn
            this.Title = "Đăng ký tài khoản thuyền viên";
        }

        private void LoadRoles()
        {
            try
            {
                if (_cachedRoles == null)
                {
                    _cachedRoles = _dbContext.VaiTros.ToList();
                    _cachedRoles.Insert(0, new VaiTro { IdVaiTro = -1, TenVaiTro = "-- Chọn vai trò --" });
                }

                comboBoxRoles.ItemsSource = _cachedRoles;
                comboBoxRoles.DisplayMemberPath = "TenVaiTro";
                comboBoxRoles.SelectedValuePath = "IdVaiTro";
                comboBoxRoles.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải vai trò: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string fullName = txtFullName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Password;
                string confirmPassword = txtConfirmPassword.Password;

                int roleId = comboBoxRoles.SelectedValue != null ? (int)comboBoxRoles.SelectedValue : -1;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(fullName) ||
                    string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (password != confirmPassword)
                {
                    MessageBox.Show("Mật khẩu xác nhận không khớp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (roleId == -1)
                {
                    MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_dbContext.NguoiDungs.Any(u => u.TaiKhoan == username))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (password.Length <= 6 || !password.Any(char.IsDigit) || !password.Any(char.IsLetter))
                {
                    MessageBox.Show("Mật khẩu phải dài hơn 6 ký tự và chứa cả chữ và số!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string hashedPassword = HashPassword(password);

                var newUser = new NguoiDung
                {
                    TaiKhoan = username,
                    MatKhau = hashedPassword,
                    HoTen = fullName,
                    Email = string.IsNullOrWhiteSpace(email) ? null : email,
                    NgayTao = DateTime.Now
                };

                _dbContext.NguoiDungs.Add(newUser);
                _dbContext.SaveChanges();

                var userRole = new VaiTroNguoiDung
                {
                    IdNguoiDung = newUser.IdNguoiDung,
                    IdVaiTro = roleId
                };

                _dbContext.VaiTroNguoiDungs.Add(userRole);
                _dbContext.SaveChanges();

                // Gán IdNguoiDung_ThuyenVien cho thuyền viên
                if (_thuyenVien != null)
                {
                    _thuyenVien.IdNguoiDung_ThuyenVien = newUser.IdNguoiDung;
                    _dbContext.ThuyenViens.Update(_thuyenVien);
                    _dbContext.SaveChanges();
                }

                MessageBox.Show("Đăng ký tài khoản thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                // Open login window and close registration window
                Login loginWindow = new Login();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                var errorMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Lỗi đăng ký: {errorMsg}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Login loginWindow = new Login();
            loginWindow.Show();
            this.Close();
        }

        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var hmac = new HMACSHA512(salt))
            {
                var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

                return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hashBytes)}";
            }
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
    }
}