using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace QuanLyTauThuyen.Views.PhieuThu
{
    public partial class DanhSachPhieuThu : Window
    {
        private readonly ContextTauCaDb _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());

        public DanhSachPhieuThu()
        {
            InitializeComponent();
            LoadRevenueList();
            LoadTripList();
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void LoadRevenueList()
        {
            var list = _context.PhieuThus
            .Include(pt => pt.ChuyenDi)
            .ThenInclude(cd => cd.ConTau)
            .Where(pt => pt.ChuyenDi != null && pt.ChuyenDi.ConTau != null && pt.ChuyenDi.ConTau.IdNguoiDung == App.CurrentUserId)
            .OrderByDescending(pt => pt.NgayLapPhieuThu)
                .Select(pt => new PhieuThuViewModel
                {
                    IdPhieuThu = pt.IdPhieuThu,
                    NgayLapPhieuThu = pt.NgayLapPhieuThu,
                    TongTienThu = pt.TongTienThu,
                    TrangThaiPhieuThu = pt.TrangThaiPhieuThu,
                    GhiChuPhieuThu = pt.GhiChuPhieuThu,
                    IdChuyenDi = pt.IdChuyenDi
                })
                .ToList();
            dataGridRevenue.ItemsSource = list;
        }


        private void LoadTripList()
        {
            var trips = _context.ChuyenDis.Include(cd => cd.ConTau)
              .Where(cd => cd.ConTau != null && cd.ConTau.IdNguoiDung == App.CurrentUserId)
              .ToList();
            cmbTrip.ItemsSource = trips;
            cmbTrip.DisplayMemberPath = "IdChuyenDi";
            cmbTrip.SelectedValuePath = "IdChuyenDi";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new ChiTietPhieuThu();
            detailWindow.Owner = this;
            if (detailWindow.ShowDialog() == true)
            {
                LoadRevenueList();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridRevenue.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu thu để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Get the selected IdPhieuThu
            int idPhieuThu;
            if (dataGridRevenue.SelectedItem is PhieuThuViewModel selected)
            {
                idPhieuThu = selected.IdPhieuThu;
            }
            else
            {
                MessageBox.Show("Không thể xác định phiếu thu được chọn.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var phieuThu = _context.PhieuThus.FirstOrDefault(pt => pt.IdPhieuThu == idPhieuThu);
            if (phieuThu == null)
            {
                MessageBox.Show("Phiếu thu không tồn tại trong cơ sở dữ liệu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            var detailWindow = new ChiTietPhieuThu(idPhieuThu);
            detailWindow.Owner = this;
            if (detailWindow.ShowDialog() == true)
            {
                LoadRevenueList();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridRevenue.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu thu để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Get selected item
            int idPhieuThu;
            if (dataGridRevenue.SelectedItem is PhieuThuViewModel selected)
            {
                idPhieuThu = selected.IdPhieuThu;
            }
            else
            {
                MessageBox.Show("Không thể xác định phiếu thu được chọn.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Confirm deletion
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu thu này không?", 
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Find the receipt
                    var phieuThu = _context.PhieuThus.Find(idPhieuThu);
                    if (phieuThu != null)
                    {
                        // Remove all detail items first
                        var chiTietList = _context.Set<Models.ChiTietPhieuThu>().Where(ct => ct.IdPhieuThu == idPhieuThu).ToList();
                        _context.Set<Models.ChiTietPhieuThu>().RemoveRange(chiTietList);
                        
                        // Then remove the receipt
                        _context.PhieuThus.Remove(phieuThu);
                        _context.SaveChanges();
                        
                        MessageBox.Show("Xóa phiếu thu thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadRevenueList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa phiếu thu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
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
            var query = _context.PhieuThus
      .Include(pt => pt.ChuyenDi)
      .ThenInclude(cd => cd.ConTau)
      .Where(pt => pt.ChuyenDi != null && pt.ChuyenDi.ConTau != null && pt.ChuyenDi.ConTau.IdNguoiDung == App.CurrentUserId)
      .AsQueryable();

            // Filter by trip
            if (cmbTrip.SelectedItem is Models.ChuyenDi selectedTrip)
            {
                query = query.Where(pt => pt.IdChuyenDi == selectedTrip.IdChuyenDi);
            }

            // Filter by date
            if (datePickerTrip.SelectedDate.HasValue)
            {
                var selectedDate = datePickerTrip.SelectedDate.Value.Date;
                query = query.Where(pt => pt.NgayLapPhieuThu.Date == selectedDate);
            }

            // Apply filters and update grid
            var filteredList = query
                .Select(pt => new PhieuThuViewModel
                {
                    IdPhieuThu = pt.IdPhieuThu,
                    NgayLapPhieuThu = pt.NgayLapPhieuThu,
                    TongTienThu = pt.TongTienThu,
                    TrangThaiPhieuThu = pt.TrangThaiPhieuThu,
                    GhiChuPhieuThu = pt.GhiChuPhieuThu,
                    IdChuyenDi = pt.IdChuyenDi
                })
                .OrderByDescending(x => x.NgayLapPhieuThu)
                .ToList();

            dataGridRevenue.ItemsSource = filteredList;
        }
    }

    public class PhieuThuViewModel
    {
        public int IdPhieuThu { get; set; }
        public DateTime NgayLapPhieuThu { get; set; }
        public decimal? TongTienThu { get; set; }
        public string TrangThaiPhieuThu { get; set; } = string.Empty;
        public string? GhiChuPhieuThu { get; set; }
        public int IdChuyenDi { get; set; }
    }
}
