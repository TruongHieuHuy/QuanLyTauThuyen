using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLyTauThuyen.Views
{
    public partial class ChiTietPhieuChi : Window
    {
        private readonly ContextTauCaDb _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        private int? _idPhieuChi;
        public ObservableCollection<ChiTietPhieuChiViewModel> ChiTietList { get; set; } = new();
        public ObservableCollection<SanPham> SanPhamList { get; set; } = new();
        public ObservableCollection<QuanLyTauThuyen.Models.ChuyenDi> ChuyenDiList { get; set; } = new();

        public ChiTietPhieuChi()
        {
            InitializeComponent();
            this.DataContext = this;
            LoadSanPhamList();
            LoadChuyenDiList();
            dgDetailExpenditure.ItemsSource = ChiTietList;
            cmbSanPham.ItemsSource = SanPhamList;

            dpNgayLap.SelectedDate = DateTime.Now;
            cmbTrangThai.SelectedIndex = 0;
            UpdateTongTien();
        }

        public ChiTietPhieuChi(int idPhieuChi)
        {
            InitializeComponent();
            this.DataContext = this;
            _idPhieuChi = idPhieuChi;
            LoadSanPhamList();
            LoadChuyenDiList();
            dgDetailExpenditure.ItemsSource = ChiTietList;
            cmbSanPham.ItemsSource = SanPhamList;

            var phieuChi = _context.PhieuChis.Find(idPhieuChi);
            if (phieuChi != null)
            {
                var chuyenDi = ChuyenDiList.FirstOrDefault(cd => cd.IdChuyenDi == phieuChi.IdChuyenDi);
                if (chuyenDi != null)
                {
                    cmbChuyenDi.SelectedItem = chuyenDi;
                }

                dpNgayLap.SelectedDate = phieuChi.NgayLapPhieuChi;
                txtGhiChu.Text = phieuChi.GhiChuPhieuChi;

                switch (phieuChi.TrangThaiPhieuChi)
                {
                    case "Đã thanh toán":
                        cmbTrangThai.SelectedIndex = 1;
                        break;
                    case "Đã hủy":
                        cmbTrangThai.SelectedIndex = 2;
                        break;
                    default:
                        cmbTrangThai.SelectedIndex = 0; 
                        break;
                }

                var chiTietList = _context.Set<Models.ChiTietPhieuChi>()
                    .Where(ct => ct.IdPhieuChi == idPhieuChi)
                    .ToList();

                foreach (var chiTiet in chiTietList)
                {
                    var sanPham = SanPhamList.FirstOrDefault(sp => sp.IdSanPham == chiTiet.IdSanPham);
                    if (sanPham != null)
                    {
                        ChiTietList.Add(new ChiTietPhieuChiViewModel
                        {
                            SanPham = sanPham,
                            SoLuong = chiTiet.SoLuongMua ?? 1,
                            DonGia = chiTiet.DonGiaMua,
                            ThanhTienChi = chiTiet.ThanhTienChi,
                            GhiChuChiTietChi = chiTiet.GhiChuChiTietChi
                        });
                    }
                }
                UpdateTongTien();
            }
        }

        private void LoadSanPhamList()
        {
            SanPhamList.Clear();
            foreach (var sp in _context.Set<SanPham>().ToList())
                SanPhamList.Add(sp);
        }

        private void LoadChuyenDiList()
        {
            // Get current user id
            int currentUserId = App.CurrentUserId;

            // Query trips belonging to the current user
            var userTrips = _context.ChuyenDis
                .Include(c => c.ConTau)
                .Include(c => c.ThuyenTruong)
                .Where(c => c.ConTau != null && c.ConTau.IdNguoiDung == currentUserId)
                .OrderByDescending(c => c.NgayXuatBen)
                .ToList();

            ChuyenDiList.Clear();
            foreach (var cd in userTrips)
                ChuyenDiList.Add(cd);

            cmbChuyenDi.ItemsSource = ChuyenDiList;
            cmbChuyenDi.DisplayMemberPath = "IdChuyenDi";
            cmbChuyenDi.SelectedValuePath = "IdChuyenDi";
        }

        private void UpdateTongTien()
        {
            decimal tongTien = ChiTietList.Sum(x => x.ThanhTienChi ?? 0);
            txtTongTien.Text = string.Format("{0:N0} VNĐ", tongTien);
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (cmbSanPham.SelectedItem is not SanPham selectedSanPham)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!decimal.TryParse(txtSoLuong.Text, out var soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!decimal.TryParse(txtDonGia.Text, out var donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var existing = ChiTietList.FirstOrDefault(x => x.SanPham.IdSanPham == selectedSanPham.IdSanPham);
            if (existing != null)
            {
                existing.SoLuong = soLuong;
                existing.DonGia = donGia;
                existing.ThanhTienChi = soLuong * donGia;
                existing.GhiChuChiTietChi = txtGhiChuChiTiet.Text;
                dgDetailExpenditure.Items.Refresh();
            }
            else
            {
                ChiTietList.Add(new ChiTietPhieuChiViewModel
                {
                    SanPham = selectedSanPham,
                    SoLuong = soLuong,
                    DonGia = donGia,
                    ThanhTienChi = soLuong * donGia,
                    GhiChuChiTietChi = txtGhiChuChiTiet.Text
                });
            }

            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtGhiChuChiTiet.Clear();
            cmbSanPham.SelectedItem = null;
            UpdateTongTien();
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgDetailExpenditure.SelectedItem is ChiTietPhieuChiViewModel selected)
            {
                ChiTietList.Remove(selected);
                UpdateTongTien();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbChuyenDi.SelectedItem is not QuanLyTauThuyen.Models.ChuyenDi selectedChuyenDi)
            {
                MessageBox.Show("Vui lòng chọn chuyến đi.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (ChiTietList.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một sản phẩm vào phiếu chi.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string trangThaiPhieuChi;
            switch (cmbTrangThai.SelectedIndex)
            {
                case 1:
                    trangThaiPhieuChi = "Đã thanh toán";
                    break;
                case 2:
                    trangThaiPhieuChi = "Đã hủy";
                    break;
                default:
                    trangThaiPhieuChi = "Chưa thanh toán";
                    break;
            }

            try
            {
                if (_idPhieuChi.HasValue)
                {
                    var phieuChi = _context.PhieuChis.FirstOrDefault(pc => pc.IdPhieuChi == _idPhieuChi.Value);
                    if (phieuChi == null)
                    {
                        MessageBox.Show("Không tìm thấy phiếu chi để cập nhật.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    phieuChi.IdChuyenDi = selectedChuyenDi.IdChuyenDi;
                    phieuChi.NgayLapPhieuChi = dpNgayLap.SelectedDate ?? DateTime.Now;
                    phieuChi.TongTienChi = ChiTietList.Sum(x => x.ThanhTienChi ?? 0);
                    phieuChi.GhiChuPhieuChi = txtGhiChu.Text;
                    phieuChi.TrangThaiPhieuChi = trangThaiPhieuChi;

                    // Remove old details
                    var oldDetails = _context.Set<Models.ChiTietPhieuChi>().Where(ct => ct.IdPhieuChi == phieuChi.IdPhieuChi).ToList();
                    _context.Set<Models.ChiTietPhieuChi>().RemoveRange(oldDetails);

                    foreach (var ct in ChiTietList)
                    {
                        var chiTiet = new Models.ChiTietPhieuChi
                        {
                            IdPhieuChi = phieuChi.IdPhieuChi,
                            IdSanPham = ct.SanPham.IdSanPham,
                            TenHangMucChi = ct.SanPham.TenSanPham,
                            SoLuongMua = ct.SoLuong,
                            DonGiaMua = ct.DonGia,
                            ThanhTienChi = ct.ThanhTienChi,
                            GhiChuChiTietChi = ct.GhiChuChiTietChi
                        };
                        _context.Add(chiTiet);
                    }
                    _context.SaveChanges();
                    MessageBox.Show("Cập nhật phiếu chi thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    var phieuChi = new Models.PhieuChi
                    {
                        IdChuyenDi = selectedChuyenDi.IdChuyenDi,
                        NgayLapPhieuChi = dpNgayLap.SelectedDate ?? DateTime.Now,
                        TongTienChi = ChiTietList.Sum(x => x.ThanhTienChi ?? 0),
                        TrangThaiPhieuChi = trangThaiPhieuChi,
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
                            TenHangMucChi = ct.SanPham.TenSanPham,
                            SoLuongMua = ct.SoLuong,
                            DonGiaMua = ct.DonGia,
                            ThanhTienChi = ct.ThanhTienChi,
                            GhiChuChiTietChi = ct.GhiChuChiTietChi
                        };
                        _context.Add(chiTiet);
                    }
                    _context.SaveChanges();
                    MessageBox.Show("Lưu phiếu chi thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMsg += "\n" + ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += "\n" + ex.InnerException.InnerException.Message;
                    }
                }
                MessageBox.Show($"Lỗi khi lưu phiếu chi: {errorMsg}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (this.IsLoaded && this.IsVisible && this.Owner != null)
            {
                this.DialogResult = false;
            }
            this.Close();
        }

        private void dgDetailExpenditure_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDetailExpenditure.SelectedItem is ChiTietPhieuChiViewModel selected)
            {
                cmbSanPham.SelectedItem = selected.SanPham;
                txtSoLuong.Text = selected.SoLuong.ToString();
                txtDonGia.Text = selected.DonGia.ToString();
                txtGhiChuChiTiet.Text = selected.GhiChuChiTietChi ?? string.Empty;
            }
            else
            {
                cmbSanPham.SelectedItem = null;
                txtSoLuong.Text = string.Empty;
                txtDonGia.Text = string.Empty;
                txtGhiChuChiTiet.Text = string.Empty;
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            if (!decimal.TryParse(e.Text, out _) && e.Text != ".")
            {
                e.Handled = true;
            }
            else if (e.Text == ".")
            {
                var textBox = sender as TextBox;
                if (textBox != null && textBox.Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
        }
    }

    public class ChiTietPhieuChiViewModel
    {
        public SanPham SanPham { get; set; } = null!;
        public decimal SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal? ThanhTienChi { get; set; }
        public string? GhiChuChiTietChi { get; set; }
    }
}