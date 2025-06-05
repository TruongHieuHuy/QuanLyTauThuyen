using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachPhieuChi : Window
    {
        private readonly ContextTauCaDb _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());

        public DanhSachPhieuChi()
        {
            InitializeComponent();
            LoadExpenditureList();
            LoadTripList();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        private void LoadExpenditureList()
        {
            var list = _context.PhieuChis
      .Include(pc => pc.ChuyenDi)
      .ThenInclude(cd => cd.ConTau)
      .Where(pc => pc.ChuyenDi != null && pc.ChuyenDi.ConTau != null && pc.ChuyenDi.ConTau.IdNguoiDung == App.CurrentUserId)
      .OrderByDescending(pc => pc.NgayLapPhieuChi)
                .Select(pc => new PhieuChiViewModel
                {
                    IdPhieuChi = pc.IdPhieuChi,
                    NgayLapPhieuChi = pc.NgayLapPhieuChi,
                    TongTienChi = pc.TongTienChi,
                    TrangThaiPhieuChi = pc.TrangThaiPhieuChi,
                    GhiChuPhieuChi = pc.GhiChuPhieuChi,
                    IdChuyenDi = pc.IdChuyenDi ?? 0 
                })
                .ToList();
            dataGridExpenditure.ItemsSource = list;
        }

        private void LoadTripList()
        {
            var trips = _context.ChuyenDis
      .Include(cd => cd.ConTau)
      .Where(cd => cd.ConTau != null && cd.ConTau.IdNguoiDung == App.CurrentUserId)
      .ToList();
            cmbTrip.ItemsSource = trips;
            cmbTrip.DisplayMemberPath = "IdChuyenDi";
            cmbTrip.SelectedValuePath = "IdChuyenDi";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new ChiTietPhieuChi();
            detailWindow.Owner = this;
            if (detailWindow.ShowDialog() == true)
            {
                var newPhieuChi = new PhieuChi
                {
                    NgayLapPhieuChi = DateTime.Now,
                    TongTienChi = 100000, // must be set
                    TrangThaiPhieuChi = "Đã chi", 
                };
                _context.PhieuChis.Add(newPhieuChi);
                _context.SaveChanges();

                LoadExpenditureList();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridExpenditure.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu chi để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int idPhieuChi;
            if (dataGridExpenditure.SelectedItem is PhieuChiViewModel selected)
            {
                idPhieuChi = selected.IdPhieuChi;
            }
            else
            {
                MessageBox.Show("Không thể xác định phiếu chi được chọn.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var phieuChi = _context.PhieuChis.FirstOrDefault(pc => pc.IdPhieuChi == idPhieuChi);
            if (phieuChi == null)
            {
                MessageBox.Show("Phiếu chi không tồn tại trong cơ sở dữ liệu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var detailWindow = new ChiTietPhieuChi(idPhieuChi);
            detailWindow.Owner = this;
            if (detailWindow.ShowDialog() == true)
            {
                LoadExpenditureList();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridExpenditure.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu chi để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int idPhieuChi;
            if (dataGridExpenditure.SelectedItem is PhieuChiViewModel selected)
            {
                idPhieuChi = selected.IdPhieuChi;
            }
            else
            {
                MessageBox.Show("Không thể xác định phiếu chi được chọn.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu chi này không?",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var phieuChi = _context.PhieuChis.Find(idPhieuChi);
                    if (phieuChi != null)
                    {
                        var chiTietList = _context.Set<Models.ChiTietPhieuChi>().Where(ct => ct.IdPhieuChi == idPhieuChi).ToList();
                        _context.Set<Models.ChiTietPhieuChi>().RemoveRange(chiTietList);

                        _context.PhieuChis.Remove(phieuChi);
                        _context.SaveChanges();

                        MessageBox.Show("Xóa phiếu chi thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadExpenditureList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa phiếu chi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void cmbTrip_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void datePickerTrip_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var query = _context.PhieuChis
      .Include(pc => pc.ChuyenDi)
      .ThenInclude(cd => cd.ConTau)
      .Where(pc => pc.ChuyenDi != null && pc.ChuyenDi.ConTau != null && pc.ChuyenDi.ConTau.IdNguoiDung == App.CurrentUserId)
      .AsQueryable();

            if (cmbTrip.SelectedItem is Models.ChuyenDi selectedTrip)
            {
                query = query.Where(pc => pc.IdChuyenDi == selectedTrip.IdChuyenDi);
            }

            if (datePickerTrip.SelectedDate.HasValue)
            {
                var selectedDate = datePickerTrip.SelectedDate.Value.Date;
                query = query.Where(pc => pc.NgayLapPhieuChi.Date == selectedDate);
            }

            var filteredList = query
                .Select(pc => new PhieuChiViewModel
                {
                    IdPhieuChi = pc.IdPhieuChi,
                    NgayLapPhieuChi = pc.NgayLapPhieuChi,
                    TongTienChi = pc.TongTienChi,
                    TrangThaiPhieuChi = pc.TrangThaiPhieuChi,
                    GhiChuPhieuChi = pc.GhiChuPhieuChi,
                    IdChuyenDi = pc.IdChuyenDi ?? 0
                })
                .OrderByDescending(x => x.NgayLapPhieuChi)
                .ToList();

            dataGridExpenditure.ItemsSource = filteredList;
        }
    }

    public class PhieuChiViewModel
    {
        public int IdPhieuChi { get; set; }
        public DateTime NgayLapPhieuChi { get; set; }
        public decimal? TongTienChi { get; set; }
        public string TrangThaiPhieuChi { get; set; } = string.Empty;
        public string? GhiChuPhieuChi { get; set; }
        public int IdChuyenDi { get; set; }
    }
}