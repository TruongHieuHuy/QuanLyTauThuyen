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
    public partial class register : Window
    {
        private readonly ContextTauCaDb _dbContext;
        private static List<VaiTro> _cachedRoles;

        public register()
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
                // Get form inputs
                string username = txtUsername.Text.Trim();
                string fullName = txtFullName.Text.Trim();
                string password = txtPassword.Password;
                string confirmPassword = txtConfirmPassword.Password;

                // Retrieve selected role ID
                int roleId = comboBoxRoles.SelectedValue != null ? (int)comboBoxRoles.SelectedValue : -1;

                // Validate inputs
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

                // Check if username already exists
                if (_dbContext.NguoiDungs.Any(u => u.TaiKhoan == username))
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Hash password
                string hashedPassword = HashPassword(password);

                // Create new user
                var newUser = new NguoiDung
                {
                    TaiKhoan = username,
                    MatKhau = hashedPassword,
                    HoTen = fullName,
                    CreatedAt = DateTime.Now,
                    LastModifiedAt = DateTime.Now
                };

                // Add user to database
                _dbContext.NguoiDungs.Add(newUser);
                _dbContext.SaveChanges();

                // Add user role
                var userRole = new VaiTroNguoiDung
                {
                    IdNguoiDung = newUser.IdNguoiDung,
                    IdVaiTro = roleId
                };

                _dbContext.VaiTroNguoiDungs.Add(userRole);
                _dbContext.SaveChanges();

                MessageBox.Show("Đăng ký tài khoản thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                // Return to login screen
                Login loginWindow = new Login();
                loginWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng ký: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            // Return to login screen
            Login loginWindow = new Login();
            loginWindow.Show();
            this.Close();
        }

        private string HashPassword(string password)
        {
            // This is a simple implementation. In real applications, use a proper hashing library
            // such as BCrypt.Net-Next, which handles salting internally.

            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var hmac = new HMACSHA512(salt))
            {
                var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Combine salt and hash into a single string
                // Format: salt:hash
                return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hashBytes)}";
            }
        }

        // Helper method to find visual child elements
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