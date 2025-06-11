using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLyTauThuyen.Views.PhieuThu
{

    public partial class ChiTietPhieuThu : Window
    {
        private readonly ContextTauCaDb _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        private int? _idPhieuThu;
        public ObservableCollection<ChiTietPhieuThuViewModel> ChiTietList { get; set; } = new();
        public ObservableCollection<ThuySan> ThuySanList { get; set; } = new();
        public ObservableCollection<Models.ChuyenDi> ChuyenDiList { get; set; } = new();

        // Constructor for creating a new receipt
        public ChiTietPhieuThu()
        {
            InitializeComponent();
            this.DataContext = this;
            LoadThuySanList();
            LoadChuyenDiList();
            dgDetailRevenue.ItemsSource = ChiTietList;
            cmbThuySan.ItemsSource = ThuySanList;

            dpNgayLap.SelectedDate = DateTime.Now;
            cmbTrangThai.SelectedIndex = 0;
            UpdateTongTien();
        }

        public ChiTietPhieuThu(int idPhieuThu)
        {
            InitializeComponent();
            this.DataContext = this;
            _idPhieuThu = idPhieuThu;
            LoadThuySanList();
            LoadChuyenDiList();
            dgDetailRevenue.ItemsSource = ChiTietList;
            cmbThuySan.ItemsSource = ThuySanList;

            var phieuThu = _context.PhieuThus.Find(idPhieuThu);
            if (phieuThu != null)
            {
                var chuyenDi = ChuyenDiList.FirstOrDefault(cd => cd.IdChuyenDi == phieuThu.IdChuyenDi);
                if (chuyenDi != null)
                {
                    cmbChuyenDi.SelectedItem = chuyenDi;
                }

                dpNgayLap.SelectedDate = phieuThu.NgayLapPhieuThu;
                txtGhiChu.Text = phieuThu.GhiChuPhieuThu;

                // Set status
                switch (phieuThu.TrangThaiPhieuThu)
                {
                    case "Đã thanh toán":
                        cmbTrangThai.SelectedIndex = 1;
                        break;
                    case "Đã hủy":
                        cmbTrangThai.SelectedIndex = 2;
                        break;
                    default:
                        cmbTrangThai.SelectedIndex = 0; // "Chưa thanh toán"
                        break;
                }

                // Load detail items
                var chiTietList = _context.Set<Models.ChiTietPhieuThu>()
                    .Where(ct => ct.IdPhieuThu == idPhieuThu)
                    .ToList();

                foreach (var chiTiet in chiTietList)
                {
                    var thuySan = ThuySanList.FirstOrDefault(ts => ts.IdThuySan == chiTiet.IdThuySan);
                    if (thuySan != null)
                    {
                        ChiTietList.Add(new ChiTietPhieuThuViewModel
                        {
                            ThuySan = thuySan,
                            SoLuongBan = chiTiet.SoLuongBan,
                            DonGiaBan = chiTiet.DonGiaBan,
                            ThanhTienThu = chiTiet.ThanhTienThu,
                            GhiChuChiTietThu = chiTiet.GhiChuChiTietThu
                        });
                    }
                }
                UpdateTongTien();
            }
        }

        private void LoadThuySanList()
        {
            ThuySanList.Clear();
            foreach (var ts in _context.Thuysans.ToList())
                ThuySanList.Add(ts);
        }

        private void LoadChuyenDiList()
        {
            var trips = _context.ChuyenDis.ToList();
            cmbChuyenDi.ItemsSource = trips;
            cmbChuyenDi.DisplayMemberPath = "IdChuyenDi";
            cmbChuyenDi.SelectedValuePath = "IdChuyenDi";
        }


        private void UpdateTongTien()
        {
            decimal tongTien = ChiTietList.Sum(x => x.ThanhTienThu ?? 0);
            txtTongTien.Text = string.Format("{0:N0} VNĐ", tongTien);
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (cmbThuySan.SelectedItem is not ThuySan selectedThuySan)
            {
                MessageBox.Show("Vui lòng chọn thủy sản.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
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

            // Prevent duplicate ThuySan in the list
            var existing = ChiTietList.FirstOrDefault(x => x.ThuySan.IdThuySan == selectedThuySan.IdThuySan);
            if (existing != null)
            {
                existing.SoLuongBan = soLuong;
                existing.DonGiaBan = donGia;
                existing.ThanhTienThu = soLuong * donGia;
                existing.GhiChuChiTietThu = txtGhiChuChiTiet.Text;
                dgDetailRevenue.Items.Refresh();
            }
            else
            {
                ChiTietList.Add(new ChiTietPhieuThuViewModel
                {
                    ThuySan = selectedThuySan,
                    SoLuongBan = soLuong,
                    DonGiaBan = donGia,
                    ThanhTienThu = soLuong * donGia,
                    GhiChuChiTietThu = txtGhiChuChiTiet.Text
                });
            }

            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtGhiChuChiTiet.Clear();
            cmbThuySan.SelectedItem = null;
            UpdateTongTien();
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgDetailRevenue.SelectedItem is ChiTietPhieuThuViewModel selected)
            {
                ChiTietList.Remove(selected);
                UpdateTongTien();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbChuyenDi.SelectedItem is not Models.ChuyenDi selectedChuyenDi)
            {
                MessageBox.Show("Vui lòng chọn chuyến đi.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (ChiTietList.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một thủy sản vào phiếu thu.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string trangThaiPhieuThu;
            switch (cmbTrangThai.SelectedIndex)
            {
                case 1:
                    trangThaiPhieuThu = "Đã thanh toán";
                    break;
                case 2:
                    trangThaiPhieuThu = "Đã hủy";
                    break;
                default:
                    trangThaiPhieuThu = "Chưa thanh toán";
                    break;
            }

            if (_idPhieuThu.HasValue)
            {
                var phieuThu = _context.PhieuThus.FirstOrDefault(pt => pt.IdPhieuThu == _idPhieuThu.Value);
                if (phieuThu == null)
                {
                    MessageBox.Show("Không tìm thấy phiếu thu để cập nhật.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                phieuThu.IdChuyenDi = selectedChuyenDi.IdChuyenDi;
                phieuThu.NgayLapPhieuThu = dpNgayLap.SelectedDate ?? DateTime.Now;
                phieuThu.TongTienThu = ChiTietList.Sum(x => x.ThanhTienThu ?? 0);
                phieuThu.GhiChuPhieuThu = txtGhiChu.Text;
                phieuThu.TrangThaiPhieuThu = trangThaiPhieuThu;

                // Remove old details
                var oldDetails = _context.Set<Models.ChiTietPhieuThu>().Where(ct => ct.IdPhieuThu == phieuThu.IdPhieuThu).ToList();
                _context.Set<Models.ChiTietPhieuThu>().RemoveRange(oldDetails);

                foreach (var ct in ChiTietList)
                {
                    var chiTiet = new Models.ChiTietPhieuThu
                    {
                        IdPhieuThu = phieuThu.IdPhieuThu,
                        IdThuySan = ct.ThuySan.IdThuySan,
                        SoLuongBan = ct.SoLuongBan,
                        DonGiaBan = ct.DonGiaBan,
                        ThanhTienThu = ct.ThanhTienThu,
                        GhiChuChiTietThu = ct.GhiChuChiTietThu
                    };
                    _context.Add(chiTiet);
                }
                _context.SaveChanges();
                MessageBox.Show("Cập nhật phiếu thu thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else 
            {
                var phieuThu = new Models.PhieuThu
                {
                    IdChuyenDi = selectedChuyenDi.IdChuyenDi,
                    NgayLapPhieuThu = dpNgayLap.SelectedDate ?? DateTime.Now,
                    TongTienThu = ChiTietList.Sum(x => x.ThanhTienThu ?? 0),
                    TrangThaiPhieuThu = trangThaiPhieuThu,
                    GhiChuPhieuThu = txtGhiChu.Text
                };
                _context.PhieuThus.Add(phieuThu);
                _context.SaveChanges();

                foreach (var ct in ChiTietList)
                {
                    var chiTiet = new Models.ChiTietPhieuThu
                    {
                        IdPhieuThu = phieuThu.IdPhieuThu,
                        IdThuySan = ct.ThuySan.IdThuySan,
                        SoLuongBan = ct.SoLuongBan,
                        DonGiaBan = ct.DonGiaBan,
                        ThanhTienThu = ct.ThanhTienThu,
                        GhiChuChiTietThu = ct.GhiChuChiTietThu
                    };
                    _context.Add(chiTiet);
                }
                _context.SaveChanges();
                MessageBox.Show("Lưu phiếu thu thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void dgDetailRevenue_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDetailRevenue.SelectedItem is ChiTietPhieuThuViewModel selected)
            {
                cmbThuySan.SelectedItem = selected.ThuySan;
                txtSoLuong.Text = selected.SoLuongBan.ToString();
                txtDonGia.Text = selected.DonGiaBan.ToString();
                txtGhiChuChiTiet.Text = selected.GhiChuChiTietThu ?? string.Empty;
            }
            else
            {
                cmbThuySan.SelectedItem = null;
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

        private void btnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgDetailRevenue.SelectedItem is ChiTietPhieuThuViewModel selected)
            {
                var result = MessageBox.Show("Bạn có chắc chắn muốn xóa mục đã chọn?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    ChiTietList.Remove(selected);
                    UpdateTongTien();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    public class ChiTietPhieuThuViewModel
    {
        public ThuySan ThuySan { get; set; } = null!;
        public decimal SoLuongBan { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal? ThanhTienThu { get; set; }
        public string? GhiChuChiTietThu { get; set; }
    }
}