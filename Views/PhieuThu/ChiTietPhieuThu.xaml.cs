using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace QuanLyTauThuyen.Views.PhieuThu
{
    public partial class ChiTietPhieuThu : Window
    {
        private readonly ContextTauCaDb _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        public ObservableCollection<ChiTietPhieuThuViewModel> ChiTietList { get; set; } = new();
        public ObservableCollection<ThuySan> ThuySanList { get; set; } = new();
        public ObservableCollection<Models.ChuyenDi> ChuyenDiList { get; set; } = new();

        // Constructor for creating a new receipt
        public ChiTietPhieuThu()
        {
            InitializeComponent();
            LoadThuySanList();
            LoadChuyenDiList();
            dgDetailRevenue.ItemsSource = ChiTietList;
            cmbThuySan.ItemsSource = ThuySanList;
            cmbChuyenDi.ItemsSource = ChuyenDiList;

            // Set default date to today
            dpNgayLap.SelectedDate = DateTime.Now;
        }

        // Constructor for editing an existing receipt
        public ChiTietPhieuThu(int idPhieuThu)
        {
            InitializeComponent();
            LoadThuySanList();
            LoadChuyenDiList();

            // Load the existing receipt
            var phieuThu = _context.PhieuThus.Find(idPhieuThu);
            if (phieuThu != null)
            {
                // Select the trip
                var chuyenDi = ChuyenDiList.FirstOrDefault(cd => cd.IdChuyenDi == phieuThu.IdChuyenDi);
                if (chuyenDi != null)
                {
                    cmbChuyenDi.SelectedItem = chuyenDi;
                }

                // Set date and note
                dpNgayLap.SelectedDate = phieuThu.NgayLapPhieuThu;
                txtGhiChu.Text = phieuThu.GhiChuPhieuThu;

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
            }

            dgDetailRevenue.ItemsSource = ChiTietList;
            cmbThuySan.ItemsSource = ThuySanList;
        }

        private void LoadThuySanList()
        {
            ThuySanList.Clear();
            foreach (var ts in _context.Thuysans.ToList())
                ThuySanList.Add(ts);
        }

        private void LoadChuyenDiList()
        {
            ChuyenDiList.Clear();
            foreach (var cd in _context.ChuyenDis.ToList())
                ChuyenDiList.Add(cd);
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (cmbThuySan.SelectedItem is not ThuySan selectedThuySan) { MessageBox.Show("Chọn thủy sản."); return; }
            if (!decimal.TryParse(txtSoLuong.Text, out var soLuong) || soLuong <= 0) { MessageBox.Show("Số lượng không hợp lệ."); return; }
            if (!decimal.TryParse(txtDonGia.Text, out var donGia) || donGia <= 0) { MessageBox.Show("Đơn giá không hợp lệ."); return; }
            var ghiChu = txtGhiChuChiTiet.Text;
            ChiTietList.Add(new ChiTietPhieuThuViewModel
            {
                ThuySan = selectedThuySan,
                SoLuongBan = soLuong,
                DonGiaBan = donGia,
                ThanhTienThu = soLuong * donGia,
                GhiChuChiTietThu = ghiChu
            });
            txtSoLuong.Text = txtDonGia.Text = txtGhiChuChiTiet.Text = string.Empty;
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgDetailRevenue.SelectedItem is ChiTietPhieuThuViewModel selected)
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
                MessageBox.Show("Vui lòng thêm ít nhất một thủy sản vào phiếu thu.");
                return;
            }
            var phieuThu = new Models.PhieuThu
            {
                IdChuyenDi = selectedChuyenDi.IdChuyenDi,
                NgayLapPhieuThu = dpNgayLap.SelectedDate ?? DateTime.Now,
                TongTienThu = ChiTietList.Sum(x => x.ThanhTienThu ?? 0),
                TrangThaiPhieuThu = "Chưa thanh toán",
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
            MessageBox.Show("Lưu phiếu thu thành công.");
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void dgDetailRevenue_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Can be used to enable/disable buttons based on selection
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            // Allow only digits and a single decimal point
            if (!decimal.TryParse(e.Text, out _) && e.Text != ".")
            {
                e.Handled = true;
            }
            else if (e.Text == ".")
            {
                // Check if there's already a decimal point
                var textBox = sender as System.Windows.Controls.TextBox;
                if (textBox != null && textBox.Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
        }
    }

    // ViewModel for DataGrid row
    public class ChiTietPhieuThuViewModel
    {
        public ThuySan ThuySan { get; set; } = null!;
        public decimal SoLuongBan { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal? ThanhTienThu { get; set; }
        public string? GhiChuChiTietThu { get; set; }
    }
}
