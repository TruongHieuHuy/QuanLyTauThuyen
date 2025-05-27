using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using QuanLyTauThuyen.Models;
using QuanLyTauThuyen.Data;
using Microsoft.Win32;
using System.IO;
using System.Collections.ObjectModel;

namespace QuanLyTauThuyen.Views.ThuyenVien
{
    /// <summary>
    /// Interaction logic for DanhSachChungChi.xaml
    /// </summary>
    public partial class DanhSachChungChi : Page
    {
        private readonly ContextTauCaDb _dbContext = new(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());
        private int _idThuyenVien;
        private ObservableCollection<ChungChi> _chungChiList = new();
        private byte[]? _hinhAnhScanBytes = null;

        public DanhSachChungChi(int idThuyenVien)
        {
            InitializeComponent();
            _idThuyenVien = idThuyenVien;
            btnChonAnhScan.Click += BtnChonAnhScan_Click;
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
                txtTenChungChi.Text = cc.TenChungChi;
                txtSoChungChi.Text = cc.SoChungChi;
                txtNoiCapChungChi.Text = cc.NoiCapChungChi;
                dpNgayCapChungChi.SelectedDate = cc.NgayCapChungChi;
                dpNgayHetHanChungChi.SelectedDate = cc.NgayHetHanChungChi;
                txtGhiChu.Text = ""; // Add GhiChu if model has it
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
                }
            }
        }
    }
}
