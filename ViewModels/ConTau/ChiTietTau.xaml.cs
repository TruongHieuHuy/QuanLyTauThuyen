using System;
using System.Windows;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.ConTau
{
    public partial class TauDetailWindow : Window
    {
        public QuanLyTauThuyen.Models.ConTau Boat { get; private set; }
        private bool isEditMode;

        public TauDetailWindow(QuanLyTauThuyen.Models.ConTau boat = null)
        {
            InitializeComponent();
            if (boat != null)
            {
                isEditMode = true;
                Boat = boat;
                txtBoatName.Text = boat.SoDangKy;
                txtType.Text = boat.Nghe;
                txtCapacity.Text = boat.CongSuatMay;
                txtLength.Text = boat.ChieuDai?.ToString() ?? "";
                txtYear.Text = boat.NamDong?.ToString() ?? "";
                dpNgayDangKiem.SelectedDate = boat.NgayDangKiem;   
                dpNgayHetHan.SelectedDate = boat.NgayHetHanDangKiem;
                txtImage.Text = boat.HinhAnhTau;
                cbStatus.SelectedIndex = boat.TrangThaiTau == "Ngừng hoạt động" ? 1 : 0;
                txtArea.Text = boat.VungHoatDong;
                txtNote.Text = boat.GhiChuTau;
            }
            else    
            {
                isEditMode = false;
                Boat = new QuanLyTauThuyen.Models.ConTau();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtBoatName.Text) ||
                string.IsNullOrWhiteSpace(txtType.Text) ||
                string.IsNullOrWhiteSpace(txtCapacity.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Boat.SoDangKy = txtBoatName.Text.Trim();
            Boat.Nghe = txtType.Text.Trim();
            Boat.CongSuatMay = txtCapacity.Text.Trim();
            Boat.ChieuDai = decimal.TryParse(txtLength.Text, out var chieuDai) ? chieuDai : null;
            Boat.NamDong = int.TryParse(txtYear.Text, out var namDong) ? namDong : null;
            Boat.NgayDangKiem = dpNgayDangKiem.SelectedDate;
            Boat.NgayHetHanDangKiem = dpNgayHetHan.SelectedDate;
            Boat.HinhAnhTau = txtImage.Text.Trim();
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
