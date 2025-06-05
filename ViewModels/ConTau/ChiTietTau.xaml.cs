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
            if (boat != null)
            {
                isEditMode = true;
                Boat = boat;
                txtSoDangKy.Text = boat.SoDangKy;
                txtOwnerId.Text = boat.TenChuTau;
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
            if (string.IsNullOrWhiteSpace(txtSoDangKy.Text) ||
                string.IsNullOrWhiteSpace(txtType.Text) ||
                string.IsNullOrWhiteSpace(txtCapacity.Text) ||
                string.IsNullOrWhiteSpace(txtOwnerId.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int? namDong = int.TryParse(txtYear.Text, out var parsedNamDong) ? parsedNamDong : null;
            DateTime? ngayDangKiem = dpNgayDangKiem.SelectedDate;
            DateTime? ngayHetHan = dpNgayHetHan.SelectedDate;

            if (namDong.HasValue && ngayDangKiem.HasValue && ngayHetHan.HasValue)
            {
                if (!(namDong.Value <= ngayDangKiem.Value.Year && ngayDangKiem.Value < ngayHetHan.Value))
                {
                    MessageBox.Show("Năm đóng tàu phải nhỏ hơn hoặc bằng năm đăng kiểm và ngày đăng kiểm phải nhỏ hơn ngày hết hạn.", "Lỗi dữ liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            Boat.SoDangKy = txtSoDangKy.Text.Trim();
            Boat.TenChuTau = txtOwnerId.Text.Trim();
            Boat.Nghe = txtType.Text.Trim();
            Boat.CongSuatMay = txtCapacity.Text.Trim();
            Boat.ChieuDai = decimal.TryParse(txtLength.Text, out var chieuDai) ? chieuDai : null;
            Boat.NamDong = namDong;
            Boat.NgayDangKiem = ngayDangKiem;
            Boat.NgayHetHanDangKiem = ngayHetHan;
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
