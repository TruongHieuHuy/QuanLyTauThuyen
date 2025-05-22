using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.ConTau
{
    public partial class ChiTietTau : Window
    {
        public QuanLyTauThuyen.Models.ConTau Boat { get; private set; }
        private bool isEditMode;
        private byte[]? selectedImageBytes;

        public ChiTietTau(QuanLyTauThuyen.Models.ConTau boat = null)
        {
            InitializeComponent();
            txtOwner.IsReadOnly = true;
            if (boat != null)
            {
                isEditMode = true;
                Boat = boat;
                txtSoDangKy.Text = boat.SoDangKy;
                txtType.Text = boat.Nghe;
                txtCapacity.Text = boat.CongSuatMay;
                txtLength.Text = boat.ChieuDai?.ToString() ?? "";
                txtYear.Text = boat.NamDong?.ToString() ?? "";
                dpNgayDangKiem.SelectedDate = boat.NgayDangKiem;
                dpNgayHetHan.SelectedDate = boat.NgayHetHanDangKiem;
                cbStatus.SelectedIndex = boat.TrangThaiTau == "Ngừng hoạt động" ? 3 :
                                        boat.TrangThaiTau == "Đang bảo trì" ? 2 :
                                        boat.TrangThaiTau == "Sẵn sàng hoạt động" ? 1 : 0;
                txtArea.Text = boat.VungHoatDong;
                txtNote.Text = boat.GhiChuTau;
                // Set owner name if available
                txtOwner.Text = boat.ChuTau != null ? boat.ChuTau.HoTen : string.Empty;

                // Load image preview if exists
                if (boat.HinhAnhTau != null && boat.HinhAnhTau.Length > 0)
                {
                    selectedImageBytes = boat.HinhAnhTau;
                    using (var ms = new MemoryStream(boat.HinhAnhTau))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = ms;
                        bitmap.EndInit();
                        imgPreview.Source = bitmap;
                    }
                }
            }
            else
            {
                isEditMode = false;
                Boat = new QuanLyTauThuyen.Models.ConTau();
                // Set owner name to current user
                var currentUser = App.Current.Properties["CurrentUser"] as NguoiDung;
                txtOwner.Text = currentUser != null ? currentUser.HoTen : string.Empty;
            }
        }

        private void btnChooseImage_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dlg.ShowDialog() == true)
            {
                selectedImageBytes = File.ReadAllBytes(dlg.FileName);
                using (var ms = new MemoryStream(selectedImageBytes))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = ms;
                    bitmap.EndInit();
                    imgPreview.Source = bitmap;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtSoDangKy.Text) ||
                string.IsNullOrWhiteSpace(txtType.Text) ||
                string.IsNullOrWhiteSpace(txtCapacity.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Boat.SoDangKy = txtSoDangKy.Text.Trim();
            Boat.Nghe = txtType.Text.Trim();
            Boat.CongSuatMay = txtCapacity.Text.Trim();
            Boat.ChieuDai = decimal.TryParse(txtLength.Text, out var chieuDai) ? chieuDai : null;
            Boat.NamDong = int.TryParse(txtYear.Text, out var namDong) ? namDong : null;
            Boat.NgayDangKiem = dpNgayDangKiem.SelectedDate;
            Boat.NgayHetHanDangKiem = dpNgayHetHan.SelectedDate;
            Boat.HinhAnhTau = selectedImageBytes;
            Boat.TrangThaiTau = (cbStatus.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Đang hoạt động";
            Boat.VungHoatDong = txtArea.Text.Trim();
            Boat.GhiChuTau = txtNote.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
