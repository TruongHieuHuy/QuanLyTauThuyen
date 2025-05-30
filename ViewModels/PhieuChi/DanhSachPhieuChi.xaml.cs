using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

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
            cmbTrip.SelectionChanged += cmbTrip_SelectionChanged;
            datePickerTrip.SelectedDateChanged += datePickerTrip_SelectedDateChanged;
        }

        private void LoadExpenditureList()
        {
            var list = _context.PhieuChis
                .Select(pc => new
                {
                    IdExpenditure = pc.IdPhieuChi,
                    Date = pc.NgayLapPhieuChi,
                    Amount = pc.TongTienChi,
                    Description = pc.GhiChuPhieuChi
                })
                .OrderByDescending(x => x.Date)
                .ToList();
            dataGridExpenditure.ItemsSource = list;
        }

        private void LoadTripList()
        {
            var trips = _context.ChuyenDis.ToList();
            cmbTrip.ItemsSource = trips;
            cmbTrip.DisplayMemberPath = "IdChuyenDi";
            cmbTrip.SelectedValuePath = "IdChuyenDi";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var detailWindow = new ChiTietPhieuChi();
            if (detailWindow.ShowDialog() == true)
            {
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

            dynamic selected = dataGridExpenditure.SelectedItem;
            int idPhieuChi = selected.IdExpenditure;

            // Mở cửa sổ ChiTietPhieuChi và truyền id để hiển thị dữ liệu
            var detailWindow = new ChiTietPhieuChi(idPhieuChi);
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

            dynamic selected = dataGridExpenditure.SelectedItem;
            int idPhieuChi = selected.IdExpenditure;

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
            var query = _context.PhieuChis.AsQueryable();

            // Filter by trip
            if (cmbTrip.SelectedItem is Models.ChuyenDi selectedTrip)
            {
                query = query.Where(pc => pc.IdChuyenDi == selectedTrip.IdChuyenDi);
            }

            // Filter by date
            if (datePickerTrip.SelectedDate.HasValue)
            {
                var selectedDate = datePickerTrip.SelectedDate.Value.Date;
                query = query.Where(pc => pc.NgayLapPhieuChi.Date == selectedDate);
            }

            var filteredList = query
                .Select(pc => new
                {
                    IdExpenditure = pc.IdPhieuChi,
                    Date = pc.NgayLapPhieuChi,
                    Amount = pc.TongTienChi,
                    Description = pc.GhiChuPhieuChi
                })
                .OrderByDescending(x => x.Date)
                .ToList();

            dataGridExpenditure.ItemsSource = filteredList;
        }
    }
}