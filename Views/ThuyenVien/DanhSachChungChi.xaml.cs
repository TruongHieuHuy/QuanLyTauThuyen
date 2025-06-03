using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Data;
using Microsoft.Win32;
using System.IO;
using System.Collections.ObjectModel;

namespace QuanLyTauThuyen.Views.ThuyenVien
{
    public partial class DanhSachChungChi : Page
    {
        private readonly ContextTauCaDb _dbContext = new(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        private int _idThuyenVien;
        private ObservableCollection<ChungChi> _chungChiList = new();
        private byte[]? _hinhAnhScanBytes = null;
        private ChungChi? _selectedChungChi = null;

        public DanhSachChungChi(int idThuyenVien)
        {
            InitializeComponent();
            _idThuyenVien = idThuyenVien;
            btnChonAnhScan.Click += BtnChonAnhScan_Click;
            btnLuu.Click += BtnLuu_Click;
            btnXoa.Click += BtnXoa_Click;
            dgChungChi.SelectionChanged += DgChungChi_SelectionChanged;
            LoadChungChiList();
        }

        private void LoadChungChiList()
        {
            _chungChiList = new ObservableCollection<ChungChi>(
                _dbContext.ChungChis.Where(c => c.IdThuyenVien == _idThuyenVien).ToList()
            );
            dgChungChi.ItemsSource = _chungChiList;
        }

        private void DgChungChi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgChungChi.SelectedItem is ChungChi cc)
            {
                _selectedChungChi = cc;
                txtTenChungChi.Text = cc.TenChungChi;
                txtSoChungChi.Text = cc.SoChungChi;
                txtNoiCapChungChi.Text = cc.NoiCapChungChi;
                dpNgayCapChungChi.SelectedDate = cc.NgayCapChungChi;
                dpNgayHetHanChungChi.SelectedDate = cc.NgayHetHanChungChi;
                txtGhiChu.Text = string.Empty; // No GhiChu in model
                txtHinhAnhScan.Text = string.Empty;
                _hinhAnhScanBytes = null;
                if (!string.IsNullOrEmpty(cc.HinhAnhScanChungChi))
                {
                    try
                    {
                        var bytes = Convert.FromBase64String(cc.HinhAnhScanChungChi);
                        using var ms = new MemoryStream(bytes);
                        var img = new BitmapImage();
                        img.BeginInit();
                        img.CacheOption = BitmapCacheOption.OnLoad;
                        img.StreamSource = ms;
                        img.EndInit();
                        img.Freeze();
                        imgPreviewScan.Source = img;
                        _hinhAnhScanBytes = bytes;
                    }
                    catch { imgPreviewScan.Source = null; }
                }
                else
                {
                    imgPreviewScan.Source = null;
                }
            }
            else
            {
                _selectedChungChi = null;
                ClearForm();
            }
        }

        private void BtnChonAnhScan_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                txtHinhAnhScan.Text = dlg.FileName;
                try
                {
                    _hinhAnhScanBytes = File.ReadAllBytes(dlg.FileName);
                    var image = new BitmapImage();
                    using (var stream = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read))
                    {
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = stream;
                        image.EndInit();
                        image.Freeze();
                    }
                    imgPreviewScan.Source = image;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tải hình ảnh: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    _hinhAnhScanBytes = null;
                    imgPreviewScan.Source = null;
                    txtHinhAnhScan.Text = string.Empty;
                }
            }
        }

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenChungChi.Text) || string.IsNullOrWhiteSpace(txtSoChungChi.Text) || !dpNgayCapChungChi.SelectedDate.HasValue)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_selectedChungChi == null)
            {
                // Add new
                var cc = new ChungChi
                {
                    IdThuyenVien = _idThuyenVien,
                    TenChungChi = txtTenChungChi.Text.Trim(),
                    SoChungChi = txtSoChungChi.Text.Trim(),
                    NoiCapChungChi = txtNoiCapChungChi.Text.Trim(),
                    NgayCapChungChi = dpNgayCapChungChi.SelectedDate.Value,
                    NgayHetHanChungChi = dpNgayHetHanChungChi.SelectedDate,
                    HinhAnhScanChungChi = _hinhAnhScanBytes != null ? Convert.ToBase64String(_hinhAnhScanBytes) : null
                };
                _dbContext.ChungChis.Add(cc);
                _dbContext.SaveChanges();
                _chungChiList.Add(cc);
                dgChungChi.SelectedItem = cc;
            }
            else
            {
                // Update
                var cc = _dbContext.ChungChis.FirstOrDefault(x => x.IdChungChiTV == _selectedChungChi.IdChungChiTV);
                if (cc != null)
                {
                    cc.TenChungChi = txtTenChungChi.Text.Trim();
                    cc.SoChungChi = txtSoChungChi.Text.Trim();
                    cc.NoiCapChungChi = txtNoiCapChungChi.Text.Trim();
                    cc.NgayCapChungChi = dpNgayCapChungChi.SelectedDate.Value;
                    cc.NgayHetHanChungChi = dpNgayHetHanChungChi.SelectedDate;
                    cc.HinhAnhScanChungChi = _hinhAnhScanBytes != null ? Convert.ToBase64String(_hinhAnhScanBytes) : null;
                    _dbContext.SaveChanges();
                    var idx = _chungChiList.IndexOf(_selectedChungChi);
                    if (idx >= 0)
                    {
                        _chungChiList[idx] = cc;
                        dgChungChi.Items.Refresh();
                    }
                }
            }
            MessageBox.Show("Lưu chứng chỉ thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedChungChi == null)
            {
                MessageBox.Show("Vui lòng chọn chứng chỉ để xóa.", "Chưa chọn", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa chứng chỉ này?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var cc = _dbContext.ChungChis.FirstOrDefault(x => x.IdChungChiTV == _selectedChungChi.IdChungChiTV);
                if (cc != null)
                {
                    _dbContext.ChungChis.Remove(cc);
                    _dbContext.SaveChanges();
                    _chungChiList.Remove(_selectedChungChi);
                    ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            txtTenChungChi.Text = string.Empty;
            txtSoChungChi.Text = string.Empty;
            txtNoiCapChungChi.Text = string.Empty;
            dpNgayCapChungChi.SelectedDate = null;
            dpNgayHetHanChungChi.SelectedDate = null;
            txtGhiChu.Text = string.Empty;
            txtHinhAnhScan.Text = string.Empty;
            imgPreviewScan.Source = null;
            _hinhAnhScanBytes = null;
            _selectedChungChi = null;
        }
    }
}
