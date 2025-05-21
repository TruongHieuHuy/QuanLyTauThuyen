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
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Models;
using System.Security;

namespace QuanLyTauThuyen.View
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        private readonly ContextTauCaDb _dbContext;

        public Login()
        {
            InitializeComponent();
            _dbContext = App.DbContext;

            this.Loaded += (s, e) =>
            {
                var usernameBox = this.FindName("txtUsername") as TextBox;
                var passwordBox = this.FindName("txtPassword") as PasswordBox;
                if (usernameBox != null) usernameBox.Text = "123";
                if (passwordBox != null) passwordBox.Password = "123";
            };



            var loginButton = this.FindName("btnLogin") as Button ?? this.FindName("btnDangNhap") as Button;
            if (loginButton == null)
            {
                var buttons = FindVisualChildren<Button>(this);
                loginButton = buttons.FirstOrDefault(b => b.Content?.ToString() == "Đăng nhập");
            }

            var registerButton = this.FindName("btnRegister") as Button ?? this.FindName("btnDangKy") as Button;
            if (registerButton == null)
            {
                var buttons = FindVisualChildren<Button>(this);
                registerButton = buttons.FirstOrDefault(b => b.Content?.ToString() == "Đăng ký");
            }

            if (loginButton != null)
            {
                loginButton.Click -= BtnLogin_Click;
                loginButton.Click += BtnLogin_Click;
            }

            if (registerButton != null)
            {
                registerButton.Click -= BtnRegister_Click;
                registerButton.Click += BtnRegister_Click;
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Password;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var user = _dbContext.NguoiDungs
                    .Include(u => u.VaiTroNguoiDungs)
                    .ThenInclude(vt => vt.VaiTro)
                    .FirstOrDefault(u => u.TaiKhoan == username);

                if (user == null)
                {
                    MessageBox.Show("Tên đăng nhập không tồn tại!", "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Verify password
                if (VerifyPassword(password, user.MatKhau))
                {
                    var roles = user.VaiTroNguoiDungs.Select(vt => vt.VaiTro.TenVaiTro).ToList();
                    string roleList = string.Join(", ", roles);

                    // Set current user properties
                    App.CurrentUserId = user.IdNguoiDung;
                    App.Current.Properties["CurrentUser"] = user;
                    App.Current.Properties["CurrentUserRoles"] = roles;

                    MessageBox.Show($"Đăng nhập thành công!\nXin chào {user.HoTen}\nVai trò: {roleList}\nId người dùng: {App.CurrentUserId}",
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                    MainWindow trangChuWindow = new MainWindow();
                    trangChuWindow.DataContext = user;
                    trangChuWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            register registerWindow = new register();
            registerWindow.Show();
            this.Close();
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                var parts = hashedPassword.Split(':');
                if (parts.Length != 2)
                    return false;

                var salt = Convert.FromBase64String(parts[0]);
                var storedHash = Convert.FromBase64String(parts[1]);
                using (var hmac = new HMACSHA512(salt))
                {
                    var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

                    for (int i = 0; i < computedHash.Length; i++)
                    {
                        if (i >= storedHash.Length || computedHash[i] != storedHash[i])
                            return false;
                    }
                }
                return true;
            }
            catch
            {
                return false;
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