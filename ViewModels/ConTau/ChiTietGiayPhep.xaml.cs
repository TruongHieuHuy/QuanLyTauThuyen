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
using Microsoft.Win32;
using System.IO;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Data;

namespace QuanLyTauThuyen.Views.ConTau
{
    public partial class ChiTietGiayPhep : Window
    {
        private readonly ContextTauCaDb _dbContext = new(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        private int? _idGiayPhep = null;
        private byte[]? _hinhAnhBytes = null;
        private int _idTau = 0;

        // Add hidden fields for Ids
        private TextBox txtIdGiayPhep = new TextBox { Visibility = Visibility.Collapsed };
        private TextBox txtIdTau = new TextBox { Visibility = Visibility.Collapsed };

        public ChiTietGiayPhep(int? idGiayPhep = null, int? idTau = null)
        {
            InitializeComponent();
            // Add hidden fields to the window
            (this.Content as Grid)?.Children.Add(txtIdGiayPhep);
            (this.Content as Grid)?.Children.Add(txtIdTau);
            btnChonHinhAnh.Click += BtnChonHinhAnh_Click;
            btnLuu.Click += BtnLuu_Click;
            btnDong.Click += (s, e) => this.Close();
            _idGiayPhep = idGiayPhep;
            if (idTau.HasValue) _idTau = idTau.Value;
            if (_idGiayPhep.HasValue)
                LoadGiayPhep(_idGiayPhep.Value);
            else if (_idTau > 0)
                txtIdTau.Text = _idTau.ToString();
        }

        private void LoadGiayPhep(int idGiayPhep)
        {
            var gp = _dbContext.GiayPheps.FirstOrDefault(x => x.IdGiayPhep == idGiayPhep);
            if (gp == null) { MessageBox.Show("Không tìm thấy giấy phép."); this.Close(); return; }
            txtIdGiayPhep.Text = gp.IdGiayPhep.ToString();
            txtIdTau.Text = gp.IdTau.ToString();
            txtTenGiayPhep.Text = gp.TenGiayPhep;
            txtSoGiayPhep.Text = gp.SoGiayPhep;
            txtNoiCap.Text = gp.NoiCap;
            dpNgayCap.SelectedDate = gp.NgayCap;
            dpNgayHetHan.SelectedDate = gp.NgayHetHan;
            txtMoTaGiayPhep.Text = gp.MoTaGiayPhep;
            _hinhAnhBytes = gp.HinhAnh;
            if (_hinhAnhBytes != null)
            {
                using var ms = new MemoryStream(_hinhAnhBytes);
                var img = new BitmapImage();
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.StreamSource = ms;
                img.EndInit();
                img.Freeze();
                imgPreview.Source = img;
            }
        }

        private void BtnChonHinhAnh_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                txtHinhAnh.Text = dlg.FileName;
                try
                {
                    _hinhAnhBytes = File.ReadAllBytes(dlg.FileName);
                    var image = new BitmapImage();
                    using (var stream = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                        image.Freeze();
                    }
                    imgPreview.Source = image;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tải hình ảnh: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            int idTau = _idTau;
            if (string.IsNullOrWhiteSpace(txtTenGiayPhep.Text) || string.IsNullOrWhiteSpace(txtSoGiayPhep.Text) || !dpNgayCap.SelectedDate.HasValue)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc.");
                return;
            }
            GiayPhep gp;
            if (_idGiayPhep.HasValue)
            {
                gp = _dbContext.GiayPheps.FirstOrDefault(x => x.IdGiayPhep == _idGiayPhep.Value);
                if (gp == null) { MessageBox.Show("Không tìm thấy giấy phép để cập nhật."); return; }
            }
            else
            {
                gp = new GiayPhep();
                _dbContext.GiayPheps.Add(gp);
            }
            gp.IdTau = idTau;
            gp.TenGiayPhep = txtTenGiayPhep.Text.Trim();
            gp.SoGiayPhep = txtSoGiayPhep.Text.Trim();
            gp.NoiCap = txtNoiCap.Text.Trim();
            gp.NgayCap = dpNgayCap.SelectedDate.Value;
            gp.NgayHetHan = dpNgayHetHan.SelectedDate;
            gp.MoTaGiayPhep = txtMoTaGiayPhep.Text.Trim();
            gp.HinhAnh = _hinhAnhBytes;
            _dbContext.SaveChanges();
            MessageBox.Show("Lưu giấy phép thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            this.DialogResult = true;
            this.Close();
        }
    }
}
