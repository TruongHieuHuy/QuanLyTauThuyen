using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.ThongKe
{
    public partial class ThongKeTongHop : Page
    {
        private readonly ContextTauCaDb _context;
        private List<QuanLyTauThuyen.Models.ChuyenDi> _allTrips;
        private List<QuanLyTauThuyen.Models.ChuyenDi> _filteredTrips;
        public ThongKeTongHop()
        {
            InitializeComponent();
            _context = App.DbContext ?? new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
            LoadFilters();
            LoadTripList();
            LoadChuyenDiFilter();
            btnLoc.Click += BtnLoc_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Window.GetWindow(this)?.Close();
            dgThongKe.SelectionChanged += dgThongKe_SelectionChanged;
            cmbChuyenDiFilter.SelectionChanged += cmbChuyenDiFilter_SelectionChanged;
            cmbTrangThai.SelectionChanged += cmbTrangThai_SelectionChanged;
            cmbTau.SelectionChanged += cmbTau_SelectionChanged;
        }

        private void LoadFilters()
        {
            var tauList = _context.ConTaus.ToList();
            cmbTau.ItemsSource = tauList;
            cmbTau.DisplayMemberPath = "SoDangKy";
            cmbTau.SelectedValuePath = "IdTau";
        }

        private void LoadChuyenDiFilter()
        {
            int currentUserId = App.CurrentUserId;
            var chuyenDiList = _context.ChuyenDis
                .Include(cd => cd.ConTau)
                .Where(cd => cd.ConTau != null && cd.ConTau.IdNguoiDung == currentUserId)
                .OrderByDescending(cd => cd.NgayXuatBen)
                .Select(cd => new { IdChuyenDi = cd.IdChuyenDi, MaHienThi = $"CD-{cd.IdChuyenDi:D4}" })
                .ToList();

            cmbChuyenDiFilter.ItemsSource = chuyenDiList;
            cmbChuyenDiFilter.DisplayMemberPath = "MaHienThi";
            cmbChuyenDiFilter.SelectedValuePath = "IdChuyenDi";
        }

        private void LoadTripList()
        {
            _allTrips = _context.ChuyenDis
                .Include(cd => cd.ConTau)
                .Include(cd => cd.ThuyenTruong)
                .Include(cd => cd.PhieuThus)
                .Include(cd => cd.PhieuChis)
                .Include(cd => cd.NhatKyKhaiThacs)
                    .ThenInclude(nk => nk.ChiTietNhatKyKhaiThacs)
                .Include(cd => cd.ChiTietChuyenDis)
                    .ThenInclude(ct => ct.ThuyenVien)
                        .ThenInclude(tv => tv.ChucVu)
                .ToList();
            ApplyTripFilter();
        }

        private void ApplyTripFilter()
        {
            int currentUserId = App.CurrentUserId;
            int? idTau = cmbTau.SelectedValue as int?;
            int? idChuyenDi = cmbChuyenDiFilter.SelectedValue as int?;
            string trangThai = (cmbTrangThai.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Tất cả";
            _filteredTrips = _allTrips
                .Where(trip =>
                    (trip.ConTau != null && trip.ConTau.IdNguoiDung == currentUserId) &&
                    (idTau == null || trip.IdTau == idTau) &&
                    (idChuyenDi == null || trip.IdChuyenDi == idChuyenDi) &&
                    (trangThai == "Tất cả" || trip.TrangThaiChuyenDi == trangThai)
                )
                .ToList();
            dgThongKe.ItemsSource = _filteredTrips.Select(trip => new
            {
                MaHienThi = $"CD-{trip.IdChuyenDi:D4}",
                TenTau = trip.ConTau?.SoDangKy,
                TenThuyenTruong = trip.ThuyenTruong?.HoTenThuyenVien,
                NgayXuatBen = trip.NgayXuatBen,
                NgayCapBen = trip.NgayCapBen,
                TongThu = trip.PhieuThus.Sum(pt => pt.TongTienThu),
                TongChi = trip.PhieuChis.Sum(pc => pc.TongTienChi),
                LoiNhuan = trip.PhieuThus.Sum(pt => pt.TongTienThu) - trip.PhieuChis.Sum(pc => pc.TongTienChi),
                TrangThai = trip.TrangThaiChuyenDi,
                TripObj = trip
            }).ToList();
        }

        private void BtnLoc_Click(object sender, RoutedEventArgs e)
        {
            ApplyTripFilter();
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            cmbTau.SelectedIndex = -1;
            cmbTrangThai.SelectedIndex = 0;
            cmbChuyenDiFilter.SelectedIndex = -1;
            LoadTripList();
        }

        private void dgThongKe_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var row = dgThongKe.SelectedItem;
            if (row != null)
            {
                var tripProp = row.GetType().GetProperty("TripObj");
                if (tripProp != null)
                {
                    var trip = tripProp.GetValue(row) as QuanLyTauThuyen.Models.ChuyenDi;
                    if (trip != null)
                    {
                        ShowTripDetail(trip);
                    }
                }
            }
        }

        private void cmbChuyenDiFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyTripFilter();
        }

        private void cmbTrangThai_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyTripFilter();
        }

        private void cmbTau_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyTripFilter();
        }

        private void ShowTripDetail(QuanLyTauThuyen.Models.ChuyenDi trip)
        {
            // Header
            txtTrangThai.Text = trip.TrangThaiChuyenDi;
            txtTrangThai2.Text = trip.TrangThaiChuyenDi;
            txtMaChuyenDi.Text = $"CD-{trip.IdChuyenDi:D4}";
            txtTenTau.Text = trip.ConTau?.SoDangKy ?? "";
            txtNgayXuatBen.Text = trip.NgayXuatBen?.ToString("dd/MM/yyyy") ?? "";
            txtNgayCapBen.Text = trip.NgayCapBen?.ToString("dd/MM/yyyy") ?? "";
            txtThuyenTruong.Text = trip.ThuyenTruong?.HoTenThuyenVien ?? "";
            // Summary
            var tongThu = trip.PhieuThus.Sum(pt => pt.TongTienThu);
            var tongChi = trip.PhieuChis.Sum(pc => pc.TongTienChi);
            var loiNhuan = tongThu - tongChi;
            txtTongThu.Text = $"{tongThu:N0} VNĐ";
            txtSoPhieuThu.Text = $"{trip.PhieuThus.Count} phiếu";
            txtTongChi.Text = $"{tongChi:N0} VNĐ";
            txtSoPhieuChi.Text = $"{trip.PhieuChis.Count} phiếu";
            txtLoiNhuan.Text = $"{loiNhuan:N0} VNĐ";
            txtPhanTramLoiNhuan.Text = tongThu > 0 ? $"{(loiNhuan * 100 / tongThu):N0}%" : "0%";
            // Thủy sản khai thác
            var thuySanList = trip.NhatKyKhaiThacs
                .SelectMany(nk => nk.ChiTietNhatKyKhaiThacs)
                .GroupBy(ct => ct.ThuySan?.TenThuySan)
                .Select(g => new
                {
                    TenThuySan = g.Key,
                    SanLuong = g.Sum(x => x.SoLuongUocTinh),
                    DonGiaTrungBinh = 0m, 
                    ThanhTien = 0m 
                }).ToList();
            txtTongSanLuong.Text = $"{thuySanList.Sum(x => x.SanLuong):N0} kg";
            txtSoLoaiThuySan.Text = $"{thuySanList.Count} loài";
            dgThuySan.ItemsSource = thuySanList;
            // Phiếu thu
            dgPhieuThu.ItemsSource = trip.PhieuThus.ToList();
            // Phiếu chi
            dgPhieuChi.ItemsSource = trip.PhieuChis.ToList();
            // Thuyền viên
            var thuyenVienList = trip.ChiTietChuyenDis
                .Select(ct => new
                {
                    HoTenThuyenVien = ct.ThuyenVien?.HoTenThuyenVien,
                    TenChucVu = ct.ThuyenVien?.ChucVu?.TenChucVu,
                    VaiTroTrongChuyen = ct.VaiTroTrongChuyen,
                    CCCD = ct.ThuyenVien?.CCCD,
                    SDT = ct.ThuyenVien?.SDT
                }).ToList();
            dgThuyenVien.ItemsSource = thuyenVienList;
        }

        // Xuất PDF
        private void BtnXuatPDF_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng xuất PDF chưa được triển khai.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // In Báo Cáo
        private void BtnInBaoCao_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng in báo cáo chưa được triển khai.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
