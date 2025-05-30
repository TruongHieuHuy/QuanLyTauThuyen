using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace QuanLyTauThuyen.Views
{
    public partial class ChiTietPhieuChi : Window
    {
        private readonly ContextTauCaDb _context;

        public ChiTietPhieuChi(int idPhieuChi)
        {
            InitializeComponent();
            _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
            LoadPhieuChiDetails(idPhieuChi);
        }

        public ChiTietPhieuChi()
        {
            InitializeComponent();
            _context = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        }

        private void LoadPhieuChiDetails(int idPhieuChi)
        {
            var phieuChi = _context.PhieuChis.Find(idPhieuChi);
            if (phieuChi != null)
            {
                txtIdPhieuChi.Text = phieuChi.IdPhieuChi.ToString();
                cmbChuyenDi.SelectedValue = phieuChi.IdChuyenDi;
                dpNgayLap.SelectedDate = phieuChi.NgayLapPhieuChi;
                txtTongTien.Text = phieuChi.TongTienChi.ToString();
                txtGhiChu.Text = phieuChi.GhiChuPhieuChi;

                var chiTietList = _context.Set<Models.ChiTietPhieuChi>()
                    .Where(ct => ct.IdPhieuChi == idPhieuChi)
                    .ToList();

                dgDetailExpenditure.ItemsSource = new ObservableCollection<Models.ChiTietPhieuChi>(chiTietList);
            }
        }
    }
}