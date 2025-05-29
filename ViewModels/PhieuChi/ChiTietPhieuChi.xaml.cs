using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace QuanLyTauThuyen.Views.PhieuChi
{
    public partial class ChiTietPhieuChi : Window
    {
        private readonly ContextTauCaDb _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        public ObservableCollection<ChiTietPhieuChiViewModel> ChiTietList { get; set; } = new();
        public ObservableCollection<SanPham> SanPhamList { get; set; } = new();
        public ObservableCollection<Models.ChuyenDi> ChuyenDiList { get; set; } = new();

        public ChiTietPhieuChi()
        {
            InitializeComponent();
            LoadSanPhamList();
            LoadChuyenDiList();
            dgDetailExpense.ItemsSource = ChiTietList;
            cmbSanPham.ItemsSource = SanPhamList;
            cmbChuyenDi.ItemsSource = ChuyenDiList;

            dpNgayLap.SelectedDate = DateTime.Now;
        }

        private void LoadSanPhamList()
        {
            SanPhamList.Clear();
            foreach (var sp in _context.SanPhams.ToList())
                SanPhamList.Add(sp);
        }

        private void LoadChuyenDiList()
        {
            ChuyenDiList.Clear();
            foreach (var cd in _context.ChuyenDis.ToList())
                ChuyenDiList.Add(cd);
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (cmbSanPham.SelectedItem is not SanPham selectedSanPham) { MessageBox.Show("Chọn sản phẩm."); return; }
            if (!decimal.TryParse(txtSoLuong.Text, out var soLuong) || soLuong <= 0) { MessageBox.Show("Số lượng không hợp lệ."); return; }
            if (!decimal.TryParse(txtDonGia.Text, out var donGia) || donGia <= 0) { MessageBox.Show("Đơn giá không hợp lệ."); return; }
            var ghiChu = txtGhiChuChiTiet.Text;
            ChiTietList.Add(new ChiTietPhieuChiViewModel
            {
                SanPham = selectedSanPham,
                TenHangMucChi = selectedSanPham.TenSanPham,
                SoLuongMua = soLuong,
                DonGiaMua = donGia,
                ThanhTienChi = soLuong * donGia,
                GhiChuChiTietChi = ghiChu
            });
            txtSoLuong.Text = txtDonGia.Text = txtGhiChuChiTiet.Text = string.Empty;
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgDetailExpense.SelectedItem is ChiTietPhieuChiViewModel selected)
            {
                ChiTietList.Remove(selected);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbChuyenDi.SelectedItem is not Models.ChuyenDi selectedChuyenDi)
            {
                MessageBox.Show("Vui lòng chọn chuyến đi.");
                return;
            }
            if (ChiTietList.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một sản phẩm vào phiếu chi.");
                return;
            }
            var phieuChi = new Models.PhieuChi
            {
                IdChuyenDi = selectedChuyenDi.IdChuyenDi,
                NgayLapPhieuChi = dpNgayLap.SelectedDate ?? DateTime.Now,
                TongTienChi = ChiTietList.Sum(x => x.ThanhTienChi ?? 0),
                TrangThaiPhieuChi = "Chưa thanh toán",
                LyDoChi = txtLyDoChi.Text,
                GhiChuPhieuChi = txtGhiChu.Text
            };
            _context.PhieuChis.Add(phieuChi);
            _context.SaveChanges();
            foreach (var ct in ChiTietList)
            {
                var chiTiet = new Models.ChiTietPhieuChi
                {
                    IdPhieuChi = phieuChi.IdPhieuChi,
                    IdSanPham = ct.SanPham.IdSanPham,
                    TenHangMucChi = ct.TenHangMucChi,
                    SoLuongMua = ct.SoLuongMua,
                    DonGiaMua = ct.DonGiaMua,
                    ThanhTienChi = ct.ThanhTienChi,
                    GhiChuChiTietChi = ct.GhiChuChiTietChi
                };
                _context.Add(chiTiet);
            }
            _context.SaveChanges();
            MessageBox.Show("Lưu phiếu chi thành công.");
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void dgDetailExpense_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Can be used to enable/disable buttons based on selection
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            if (!decimal.TryParse(e.Text, out _) && e.Text != ".")
            {
                e.Handled = true;
            }
            else if (e.Text == ".")
            {
                var textBox = sender as System.Windows.Controls.TextBox;
                if (textBox != null && textBox.Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
        }
    }

    // ViewModel for DataGrid row
    public class ChiTietPhieuChiViewModel
    {
        public SanPham SanPham { get; set; } = null!;
        public string TenHangMucChi { get; set; } = null!;
        public decimal SoLuongMua { get; set; }
        public decimal DonGiaMua { get; set; }
        public decimal? ThanhTienChi { get; set; }
        public string? GhiChuChiTietChi { get; set; }
    }
}