using System;
using System.Linq;
using System.Windows;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Modals;

namespace QuanLyTauThuyen.Views
{
    public partial class pageCrewmember : Window
    {
        private readonly ContextTauCaDb _context;

        public pageCrewmember()
        {
            InitializeComponent();
            _context = new ContextTauCaDb();
            LoadFilters();
            LoadCrewmembers();
        }

        private void LoadFilters()
        {
            cboOwner.ItemsSource = _context.ConTaus.Select(t => t.TenChuTau).Distinct().ToList();
            cboIdTau.ItemsSource = _context.ConTaus.Select(t => t.MaSoTau).Distinct().ToList();
        }

        private void LoadCrewmembers()
        {
            dataGridCrewmembers.ItemsSource = _context.ThuyenViens.ToList();
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            var owner = cboOwner.SelectedItem as string;
            var idTau = cboIdTau.SelectedItem as string;

            var query = _context.ThuyenViens.AsQueryable();

            if (!string.IsNullOrEmpty(owner))
            {
                query = query.Where(tv => _context.ConTaus.Any(t => t.TenChuTau == owner && t.IdTau == tv.IdThuyenVien));
            }

            if (!string.IsNullOrEmpty(idTau))
            {
                query = query.Where(tv => _context.ConTaus.Any(t => t.MaSoTau == idTau && t.IdTau == tv.IdThuyenVien));
            }

            dataGridCrewmembers.ItemsSource = query.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var newCrewmember = new ThuyenVien
            {
                MaThuyenVien = "New",
                TenThuyenVien = "New Member",
                CCCD = "000000000",
                SDT = "0000000000",
                DiaChi = "Unknown"
            };

            _context.ThuyenViens.Add(newCrewmember);
            _context.SaveChanges();
            LoadCrewmembers();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridCrewmembers.SelectedItem is ThuyenVien selectedCrewmember)
            {
                selectedCrewmember.TenThuyenVien = "Updated Name";
                _context.SaveChanges();
                LoadCrewmembers();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridCrewmembers.SelectedItem is ThuyenVien selectedCrewmember)
            {
                _context.ThuyenViens.Remove(selectedCrewmember);
                _context.SaveChanges();
                LoadCrewmembers();
            }
        }
    }
}
