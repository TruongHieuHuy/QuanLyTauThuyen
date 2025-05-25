using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using iTextSharp.text;
using iTextSharp.text.pdf;
using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.ThongKe
{
    /// <summary>
    /// Interaction logic for ChiTietThongKe.xaml
    /// </summary>
    public partial class ChiTietThongKe : Window
    {
        private readonly ContextTauCaDb _context;
        private int _selectedChuyenDiId = 0;
        private Models.ChuyenDi _selectedChuyenDi;
        private ObservableCollection<Models.PhieuThu> _phieuThus = new ObservableCollection<Models.PhieuThu>();
        private ObservableCollection<Models.PhieuChi> _phieuChis = new ObservableCollection<Models.PhieuChi>();
        private ObservableCollection<ThuySanThongKeViewModel> _thuySans = new ObservableCollection<ThuySanThongKeViewModel>();
        private ObservableCollection<ThuyenVienThongKeViewModel> _thuyenViens = new ObservableCollection<ThuyenVienThongKeViewModel>();

        // Dữ liệu cho biểu đồ
        public SeriesCollection SeriesCollection { get; set; }
        public string[] Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }
        public ChartValues<double> ThuValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> ChiValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> LoiNhuanValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> SanLuongValues { get; set; } = new ChartValues<double>();
        public ChartValues<double> DoanhThuValues { get; set; } = new ChartValues<double>();

        public ChiTietThongKe()
        {
            InitializeComponent();
            
            _context = App.DbContext ?? new ContextTauCaDb(new DbContextOptions<ContextTauCaDb>());
            
            LoadChuyenDiList();
            InitializeChart();
            
            // Set data context cho biểu đồ
            this.DataContext = this;
        }

        private void InitializeChart()
        {
            SeriesCollection = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Thu",
                    Values = ThuValues
                },
                new ColumnSeries
                {
                    Title = "Chi",
                    Values = ChiValues
                },
                new ColumnSeries
                {
                    Title = "Lợi nhuận",
                    Values = LoiNhuanValues
                }
            };

            Labels = new[] { "Chuyến đi" };
            YFormatter = value => value.ToString("N0") + " VNĐ";
        }

        private void LoadChuyenDiList()
        {
            try
            {
                // Lấy chuyến đi của người dùng hiện tại
                int currentUserId = App.CurrentUserId;
                var chuyenDiList = _context.ChuyenDis
                    .Include(c => c.ConTau)
                    .Include(c => c.ThuyenTruong)
                    .Where(c => c.ConTau.IdNguoiDung_ChuTau == currentUserId)
                    .OrderByDescending(c => c.NgayXuatBen)
                    .ToList();

                var chuyenDiViewModels = chuyenDiList.Select(c => new ChuyenDiViewModel
                {
                    IdChuyenDi = c.IdChuyenDi,
                    MaHienThi = $"CD{c.IdChuyenDi:D4} - {c.ConTau?.TenTau ?? "Không xác định"} ({c.NgayXuatBen?.ToString("dd/MM/yyyy") ?? "Chưa xác định"} - {c.NgayCapBen?.ToString("dd/MM/yyyy") ?? "Chưa xác định"})",
                    ChuyenDiRef = c,
                    TrangThaiChuyenDi = c.TrangThaiChuyenDi
                }).ToList();

                cmbChuyenDi.ItemsSource = chuyenDiViewModels;
                
                if (chuyenDiViewModels.Count > 0)
                {
                    cmbChuyenDi.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Không có chuyến đi nào được tìm thấy.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyến đi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbChuyenDi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbChuyenDi.SelectedItem is ChuyenDiViewModel selectedViewModel)
            {
                _selectedChuyenDiId = selectedViewModel.IdChuyenDi;
                _selectedChuyenDi = selectedViewModel.ChuyenDiRef;
                
                // Kiểm tra trạng thái chuyến đi
                if (_selectedChuyenDi.TrangThaiChuyenDi == "Đã hoàn thành")
                {
                    txtThongBaoTrangThai.Text = "Chuyến đi đã hoàn thành. Có thể xem thống kê đầy đủ.";
                    txtThongBaoTrangThai.Foreground = System.Windows.Media.Brushes.Green;
                    
                    // Hiển thị thông tin chuyến đi
                    DisplayChuyenDiInfo();
                    
                    // Load dữ liệu thống kê
                    LoadStatisticsData();
                }
                else
                {
                    txtThongBaoTrangThai.Text = "Chuyến đi chưa hoàn thành. Thống kê có thể không đầy đủ.";
                    txtThongBaoTrangThai.Foreground = System.Windows.Media.Brushes.Red;
                    
                    // Hiển thị thông tin cơ bản
                    DisplayChuyenDiInfo();
                    
                    // Xóa dữ liệu thống kê
                    ClearStatisticsData();
                }
            }
        }

        private void DisplayChuyenDiInfo()
        {
            if (_selectedChuyenDi != null)
            {
                txtMaChuyenDi.Text = $"CD{_selectedChuyenDi.IdChuyenDi:D4}";
                txtTrangThai.Text = _selectedChuyenDi.TrangThaiChuyenDi;
                txtTenTau.Text = _selectedChuyenDi.ConTau?.TenTau ?? "Không xác định";
                txtThuyenTruong.Text = _selectedChuyenDi.ThuyenTruong?.HoTenThuyenVien ?? "Không xác định";
                txtNgayXuatBen.Text = _selectedChuyenDi.NgayXuatBen?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa xác định";
                txtNgayCapBen.Text = _selectedChuyenDi.NgayCapBen?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa xác định";
                
                // Set màu trạng thái
                switch (_selectedChuyenDi.TrangThaiChuyenDi)
                {
                    case "Đã hoàn thành":
                        txtTrangThai.Foreground = System.Windows.Media.Brushes.Green;
                        break;
                    case "Đang đi":
                        txtTrangThai.Foreground = System.Windows.Media.Brushes.Blue;
                        break;
                    default:
                        txtTrangThai.Foreground = System.Windows.Media.Brushes.Gray;
                        break;
                }
            }
        }

        private void LoadStatisticsData()
        {
            try
            {
                LoadPhieuThuData();
                LoadPhieuChiData();
                LoadThuyenVienData();
                LoadThuySanData();
                UpdateTongQuanData();
                UpdateChartData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu thống kê: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPhieuThuData()
        {
            _phieuThus.Clear();
            var phieuThus = _context.PhieuThus
                .Where(pt => pt.IdChuyenDi == _selectedChuyenDiId)
                .ToList();
            
            foreach (var phieuThu in phieuThus)
            {
                _phieuThus.Add(phieuThu);
            }
            
            dgPhieuThu.ItemsSource = _phieuThus;
        }

        private void LoadPhieuChiData()
        {
            _phieuChis.Clear();
            var phieuChis = _context.PhieuChis
                .Where(pc => pc.IdChuyenDi == _selectedChuyenDiId)
                .ToList();
            
            foreach (var phieuChi in phieuChis)
            {
                _phieuChis.Add(phieuChi);
            }
            
            dgPhieuChi.ItemsSource = _phieuChis;
        }

        private void LoadThuyenVienData()
        {
            _thuyenViens.Clear();
            var chiTietChuyenDis = _context.ChiTietChuyenDis
                .Include(ct => ct.ThuyenVien)
                .ThenInclude(tv => tv.ChucVu)
                .Where(ct => ct.IdChuyenDi == _selectedChuyenDiId)
                .ToList();
            
            foreach (var chiTiet in chiTietChuyenDis)
            {
                _thuyenViens.Add(new ThuyenVienThongKeViewModel
                {
                    IdThuyenVien = chiTiet.ThuyenVien.IdThuyenVien,
                    HoTenThuyenVien = chiTiet.ThuyenVien.HoTenThuyenVien,
                    TenChucVu = chiTiet.ThuyenVien.ChucVu?.TenChucVu ?? "Không xác định",
                    VaiTroTrongChuyen = chiTiet.VaiTroTrongChuyen ?? "Thuyền viên",
                    CCCD = chiTiet.ThuyenVien.CCCD,
                    SDT = chiTiet.ThuyenVien.SDT
                });
            }
            
            dgThuyenVien.ItemsSource = _thuyenViens;
        }

        private void LoadThuySanData()
        {
            _thuySans.Clear();
            
            // Lấy tất cả chi tiết phiếu thu cho chuyến đi
            var chiTietPhieuThus = _context.Set<Models.ChiTietPhieuThu>()
                .Include(ct => ct.PhieuThu)
                .Include(ct => ct.ThuySan)
                .Where(ct => ct.PhieuThu.IdChuyenDi == _selectedChuyenDiId)
                .ToList();
            
            // Nhóm theo loại thủy sản
            var thuySanGroups = chiTietPhieuThus
                .GroupBy(ct => ct.ThuySan.IdThuySan)
                .Select(g => new
                {
                    IdThuySan = g.Key,
                    TenThuySan = g.First().ThuySan.TenThuySan,
                    SanLuong = g.Sum(ct => ct.SoLuongBan),
                    ThanhTien = g.Sum(ct => ct.ThanhTienThu ?? 0),
                    SoLuongPhieuThu = g.Select(ct => ct.IdPhieuThu).Distinct().Count()
                })
                .ToList();
            
            foreach (var ts in thuySanGroups)
            {
                _thuySans.Add(new ThuySanThongKeViewModel
                {
                    IdThuySan = ts.IdThuySan,
                    TenThuySan = ts.TenThuySan,
                    SanLuong = ts.SanLuong,
                    ThanhTien = ts.ThanhTien,
                    DonGiaTrungBinh = ts.SanLuong > 0 ? ts.ThanhTien / ts.SanLuong : 0,
                    SoPhieuThu = ts.SoLuongPhieuThu
                });
            }
            
            dgThuySan.ItemsSource = _thuySans;
        }

        private void UpdateTongQuanData()
        {
            // Tổng thu
            decimal tongThu = _phieuThus.Sum(pt => pt.TongTienThu);
            txtTongThu.Text = $"{tongThu:#,##0} VNĐ";
            txtSoPhieuThu.Text = $"{_phieuThus.Count} phiếu";
            
            // Tổng chi
            decimal tongChi = _phieuChis.Sum(pc => pc.TongTienChi);
            txtTongChi.Text = $"{tongChi:#,##0} VNĐ";
            txtSoPhieuChi.Text = $"{_phieuChis.Count} phiếu";
            
            // Lợi nhuận
            decimal loiNhuan = tongThu - tongChi;
            txtLoiNhuan.Text = $"{loiNhuan:#,##0} VNĐ";
            
            // Phần trăm lợi nhuận
            decimal phanTramLoiNhuan = tongThu > 0 ? (loiNhuan / tongThu) * 100 : 0;
            txtPhanTramLoiNhuan.Text = $"{phanTramLoiNhuan:0.##}%";
            
            // Tổng sản lượng
            decimal tongSanLuong = _thuySans.Sum(ts => ts.SanLuong);
            txtTongSanLuong.Text = $"{tongSanLuong:#,##0} kg";
            txtSoLoaiThuySan.Text = $"{_thuySans.Count} loài";
        }

        private void UpdateChartData()
        {
            decimal tongThu = _phieuThus.Sum(pt => pt.TongTienThu);
            decimal tongChi = _phieuChis.Sum(pc => pc.TongTienChi);
            decimal loiNhuan = tongThu - tongChi;
            
            ThuValues.Clear();
            ChiValues.Clear();
            LoiNhuanValues.Clear();
            SanLuongValues.Clear();
            DoanhThuValues.Clear();
            
            // Cập nhật dữ liệu cho biểu đồ thu - chi - lợi nhuận
            ThuValues.Add((double)tongThu);
            ChiValues.Add((double)tongChi);
            LoiNhuanValues.Add((double)loiNhuan);
            
            if (cmbLoaiBieuDo.SelectedIndex == 0)
            {
                // Thu - Chi - Lợi nhuận
                SeriesCollection = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Thu",
                        Values = ThuValues,
                        Fill = System.Windows.Media.Brushes.DodgerBlue
                    },
                    new ColumnSeries
                    {
                        Title = "Chi",
                        Values = ChiValues,
                        Fill = System.Windows.Media.Brushes.Crimson
                    },
                    new ColumnSeries
                    {
                        Title = "Lợi nhuận",
                        Values = LoiNhuanValues,
                        Fill = System.Windows.Media.Brushes.ForestGreen
                    }
                };
                
                Labels = new[] { "Chuyến đi" };
                YFormatter = value => value.ToString("N0") + " VNĐ";
                
                chartThongKe.Series = SeriesCollection;
                chartThongKe.AxisX[0].Labels = Labels;
            }
            else if (cmbLoaiBieuDo.SelectedIndex == 1)
            {
                // Sản lượng theo loại thủy sản
                SeriesCollection = new SeriesCollection();
                Labels = _thuySans.Select(ts => ts.TenThuySan).ToArray();
                
                var values = new ChartValues<double>();
                foreach (var ts in _thuySans)
                {
                    values.Add((double)ts.SanLuong);
                }
                
                SeriesCollection.Add(new ColumnSeries
                {
                    Title = "Sản lượng",
                    Values = values,
                    Fill = System.Windows.Media.Brushes.Orange
                });
                
                YFormatter = value => value.ToString("N0") + " kg";
                
                chartThongKe.Series = SeriesCollection;
                chartThongKe.AxisX[0].Labels = Labels;
            }
            else if (cmbLoaiBieuDo.SelectedIndex == 2)
            {
                // Doanh thu theo loại thủy sản
                SeriesCollection = new SeriesCollection();
                Labels = _thuySans.Select(ts => ts.TenThuySan).ToArray();
                
                var values = new ChartValues<double>();
                foreach (var ts in _thuySans)
                {
                    values.Add((double)ts.ThanhTien);
                }
                
                SeriesCollection.Add(new ColumnSeries
                {
                    Title = "Doanh thu",
                    Values = values,
                    Fill = System.Windows.Media.Brushes.MediumPurple
                });
                
                YFormatter = value => value.ToString("N0") + " VNĐ";
                
                chartThongKe.Series = SeriesCollection;
                chartThongKe.AxisX[0].Labels = Labels;
            }
        }

        private void ClearStatisticsData()
        {
            _phieuThus.Clear();
            _phieuChis.Clear();
            _thuySans.Clear();
            _thuyenViens.Clear();
            
            dgPhieuThu.ItemsSource = _phieuThus;
            dgPhieuChi.ItemsSource = _phieuChis;
            dgThuySan.ItemsSource = _thuySans;
            dgThuyenVien.ItemsSource = _thuyenViens;
            
            // Reset tổng quan
            txtTongThu.Text = "0 VNĐ";
            txtSoPhieuThu.Text = "0 phiếu";
            txtTongChi.Text = "0 VNĐ";
            txtSoPhieuChi.Text = "0 phiếu";
            txtLoiNhuan.Text = "0 VNĐ";
            txtPhanTramLoiNhuan.Text = "0%";
            txtTongSanLuong.Text = "0 kg";
            txtSoLoaiThuySan.Text = "0 loài";
            
            // Reset biểu đồ
            ThuValues.Clear();
            ChiValues.Clear();
            LoiNhuanValues.Clear();
            SanLuongValues.Clear();
            DoanhThuValues.Clear();
            
            ThuValues.Add(0);
            ChiValues.Add(0);
            LoiNhuanValues.Add(0);
        }

        private void btnXemChiTietPhieuThu_Click(object sender, RoutedEventArgs e)
        {
            if (dgPhieuThu.SelectedItem is Models.PhieuThu selectedPhieuThu)
            {
                try
                {
                    // Tạo và hiển thị cửa sổ chi tiết phiếu thu
                    var chiTietWindow = new QuanLyTauThuyen.Views.PhieuThu.ChiTietPhieuThu();
                    // Mở ở chế độ xem
                    chiTietWindow.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi mở chi tiết phiếu thu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phiếu thu để xem chi tiết.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnXemChiTietPhieuChi_Click(object sender, RoutedEventArgs e)
        {
            if (dgPhieuChi.SelectedItem is Models.PhieuChi selectedPhieuChi)
            {
                MessageBox.Show("Chức năng xem chi tiết phiếu chi đang được phát triển.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phiếu chi để xem chi tiết.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnXemChiTietNhatKy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Tìm nhật ký khai thác cho chuyến đi
                var nhatKyKhaiThac = _context.Set<Models.NhatKyKhaiThac>()
                    .FirstOrDefault(nk => nk.IdChuyenDi == _selectedChuyenDiId);
                
                if (nhatKyKhaiThac != null)
                {
                    // Mở cửa sổ chi tiết nhật ký
                    var chiTietWindow = new QuanLyTauThuyen.Views.NhatKyKhaiThac.ChiTietNhatKyKhaiThac(nhatKyKhaiThac.IdNhatKyKhaiThac);
                    chiTietWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhật ký khai thác cho chuyến đi này.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở chi tiết nhật ký: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbLoaiBieuDo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_selectedChuyenDi != null && _selectedChuyenDi.TrangThaiChuyenDi == "Đã hoàn thành")
            {
                UpdateChartData();
            }
        }

        private void btnXuatPDF_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedChuyenDi == null || _selectedChuyenDi.TrangThaiChuyenDi != "Đã hoàn thành")
            {
                MessageBox.Show("Chỉ có thể xuất thống kê cho chuyến đi đã hoàn thành.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            
            try
            {
                // Tạo SaveFileDialog để chọn vị trí lưu file
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    FileName = $"ThongKe_CD{_selectedChuyenDi.IdChuyenDi:D4}_{DateTime.Now:yyyyMMdd}.pdf"
                };
                
                if (saveFileDialog.ShowDialog() == true)
                {
                    ExportToPdf(saveFileDialog.FileName);
                    MessageBox.Show($"Đã xuất thống kê ra file PDF thành công.\nĐường dẫn: {saveFileDialog.FileName}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file PDF: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportToPdf(string filePath)
        {
            // Tạo document
            iTextSharp.text.Document document = new iTextSharp.text.Document(PageSize.A4, 50, 50, 50, 50);
            
            // Tạo writer để ghi vào file
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
            
            document.Open();
            
            // Font Unicode cho tiếng Việt
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "Arial.ttf");
            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            Font titleFont = new Font(baseFont, 16, Font.BOLD);
            Font headerFont = new Font(baseFont, 12, Font.BOLD);
            Font normalFont = new Font(baseFont, 10, Font.NORMAL);
            Font smallFont = new Font(baseFont, 9, Font.NORMAL);
            
            // Tiêu đề
            Paragraph title = new Paragraph("THỐNG KÊ CHI TIẾT CHUYẾN ĐI", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new Paragraph("\n"));
            
            // Thông tin chuyến đi
            Paragraph tripInfo = new Paragraph();
            tripInfo.Add(new Chunk($"Mã chuyến: CD{_selectedChuyenDi.IdChuyenDi:D4} - {_selectedChuyenDi.ConTau?.TenTau ?? "Không xác định"}\n", normalFont));
            tripInfo.Add(new Chunk($"Thuyền trưởng: {_selectedChuyenDi.ThuyenTruong?.HoTenThuyenVien ?? "Không xác định"}\n", normalFont));
            tripInfo.Add(new Chunk($"Xuất bến: {_selectedChuyenDi.NgayXuatBen?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa xác định"} - Cập bến: {_selectedChuyenDi.NgayCapBen?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa xác định"}\n", normalFont));
            tripInfo.Add(new Chunk($"Trạng thái: {_selectedChuyenDi.TrangThaiChuyenDi}\n", normalFont));
            document.Add(tripInfo);
            
            document.Add(new Paragraph("\n", normalFont));
            
            // Tổng quan
            PdfPTable summaryTable = new PdfPTable(4);
            summaryTable.WidthPercentage = 100;
            
            summaryTable.AddCell(CreateHeaderCell("TỔNG THU", headerFont));
            summaryTable.AddCell(CreateHeaderCell("TỔNG CHI", headerFont));
            summaryTable.AddCell(CreateHeaderCell("LỢI NHUẬN", headerFont));
            summaryTable.AddCell(CreateHeaderCell("THỦY SẢN KHAI THÁC", headerFont));
            
            decimal tongThu = _phieuThus.Sum(pt => pt.TongTienThu);
            decimal tongChi = _phieuChis.Sum(pc => pc.TongTienChi);
            decimal loiNhuan = tongThu - tongChi;
            decimal tongSanLuong = _thuySans.Sum(ts => ts.SanLuong);
            
            summaryTable.AddCell(CreateCell($"{tongThu:#,##0} VNĐ\n({_phieuThus.Count} phiếu)", normalFont));
            summaryTable.AddCell(CreateCell($"{tongChi:#,##0} VNĐ\n({_phieuChis.Count} phiếu)", normalFont));
            summaryTable.AddCell(CreateCell($"{loiNhuan:#,##0} VNĐ\n({(tongThu > 0 ? (loiNhuan / tongThu) * 100 : 0):0.##}%)", normalFont));
            summaryTable.AddCell(CreateCell($"{tongSanLuong:#,##0} kg\n({_thuySans.Count} loài)", normalFont));
            
            document.Add(summaryTable);
            
            document.Add(new Paragraph("\n", normalFont));
            
            // Danh sách phiếu thu
            document.Add(new Paragraph("1. DANH SÁCH PHIẾU THU", headerFont));
            
            PdfPTable phieuThuTable = new PdfPTable(5);
            phieuThuTable.WidthPercentage = 100;
            
            phieuThuTable.AddCell(CreateHeaderCell("Mã Phiếu", smallFont));
            phieuThuTable.AddCell(CreateHeaderCell("Ngày Lập", smallFont));
            phieuThuTable.AddCell(CreateHeaderCell("Số Hóa Đơn", smallFont));
            phieuThuTable.AddCell(CreateHeaderCell("Tổng Tiền", smallFont));
            phieuThuTable.AddCell(CreateHeaderCell("Trạng Thái", smallFont));
            
            foreach (var phieuThu in _phieuThus)
            {
                phieuThuTable.AddCell(CreateCell($"{phieuThu.IdPhieuThu}", smallFont));
                phieuThuTable.AddCell(CreateCell($"{phieuThu.NgayLapPhieuThu:dd/MM/yyyy}", smallFont));
                phieuThuTable.AddCell(CreateCell($"{phieuThu.SoHoaDonThu ?? "Không có"}", smallFont));
                phieuThuTable.AddCell(CreateCell($"{phieuThu.TongTienThu:#,##0} VNĐ", smallFont));
                phieuThuTable.AddCell(CreateCell($"{phieuThu.TrangThaiPhieuThu}", smallFont));
            }
            
            document.Add(phieuThuTable);
            
            document.Add(new Paragraph("\n", normalFont));
            
            // Danh sách phiếu chi
            document.Add(new Paragraph("2. DANH SÁCH PHIẾU CHI", headerFont));
            
            PdfPTable phieuChiTable = new PdfPTable(5);
            phieuChiTable.WidthPercentage = 100;
            
            phieuChiTable.AddCell(CreateHeaderCell("Mã Phiếu", smallFont));
            phieuChiTable.AddCell(CreateHeaderCell("Ngày Lập", smallFont));
            phieuChiTable.AddCell(CreateHeaderCell("Lý Do Chi", smallFont));
            phieuChiTable.AddCell(CreateHeaderCell("Tổng Tiền", smallFont));
            phieuChiTable.AddCell(CreateHeaderCell("Trạng Thái", smallFont));
            
            foreach (var phieuChi in _phieuChis)
            {
                phieuChiTable.AddCell(CreateCell($"{phieuChi.IdPhieuChi}", smallFont));
                phieuChiTable.AddCell(CreateCell($"{phieuChi.NgayLapPhieuChi:dd/MM/yyyy}", smallFont));
                phieuChiTable.AddCell(CreateCell($"{phieuChi.LyDoChi}", smallFont));
                phieuChiTable.AddCell(CreateCell($"{phieuChi.TongTienChi:#,##0} VNĐ", smallFont));
                phieuChiTable.AddCell(CreateCell($"{phieuChi.TrangThaiPhieuChi}", smallFont));
            }
            
            document.Add(phieuChiTable);
            
            document.Add(new Paragraph("\n", normalFont));
            
            // Danh sách thủy sản
            document.Add(new Paragraph("3. THỦY SẢN KHAI THÁC", headerFont));
            
            PdfPTable thuySanTable = new PdfPTable(4);
            thuySanTable.WidthPercentage = 100;
            
            thuySanTable.AddCell(CreateHeaderCell("Tên Thủy Sản", smallFont));
            thuySanTable.AddCell(CreateHeaderCell("Sản Lượng (kg)", smallFont));
            thuySanTable.AddCell(CreateHeaderCell("Đơn Giá TB (VNĐ)", smallFont));
            thuySanTable.AddCell(CreateHeaderCell("Tổng Tiền (VNĐ)", smallFont));
            
            foreach (var thuySan in _thuySans)
            {
                thuySanTable.AddCell(CreateCell($"{thuySan.TenThuySan}", smallFont));
                thuySanTable.AddCell(CreateCell($"{thuySan.SanLuong:#,##0}", smallFont));
                thuySanTable.AddCell(CreateCell($"{thuySan.DonGiaTrungBinh:#,##0}", smallFont));
                thuySanTable.AddCell(CreateCell($"{thuySan.ThanhTien:#,##0}", smallFont));
            }
            
            document.Add(thuySanTable);
            
            document.Add(new Paragraph("\n", normalFont));
            
            // Danh sách thuyền viên
            document.Add(new Paragraph("4. THUYỀN VIÊN THAM GIA", headerFont));
            
            PdfPTable thuyenVienTable = new PdfPTable(4);
            thuyenVienTable.WidthPercentage = 100;
            
            thuyenVienTable.AddCell(CreateHeaderCell("Họ Tên", smallFont));
            thuyenVienTable.AddCell(CreateHeaderCell("Chức Vụ", smallFont));
            thuyenVienTable.AddCell(CreateHeaderCell("Vai Trò Trong Chuyến", smallFont));
            thuyenVienTable.AddCell(CreateHeaderCell("CCCD", smallFont));
            
            foreach (var thuyenVien in _thuyenViens)
            {
                thuyenVienTable.AddCell(CreateCell($"{thuyenVien.HoTenThuyenVien}", smallFont));
                thuyenVienTable.AddCell(CreateCell($"{thuyenVien.TenChucVu}", smallFont));
                thuyenVienTable.AddCell(CreateCell($"{thuyenVien.VaiTroTrongChuyen}", smallFont));
                thuyenVienTable.AddCell(CreateCell($"{thuyenVien.CCCD}", smallFont));
            }
            
            document.Add(thuyenVienTable);
            
            document.Add(new Paragraph("\n", normalFont));
            
            // Thông tin xuất báo cáo
            Paragraph footer = new Paragraph();
            footer.Add(new Chunk($"Báo cáo được xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n", smallFont));
            footer.Add(new Chunk($"Người xuất báo cáo: {App.CurrentUserId}", smallFont));
            footer.Alignment = Element.ALIGN_RIGHT;
            document.Add(footer);
            
            document.Close();
        }
        
        private PdfPCell CreateHeaderCell(string text, Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = new BaseColor(240, 240, 240);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell.Padding = 5;
            return cell;
        }
        
        private PdfPCell CreateCell(string text, Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell.Padding = 5;
            return cell;
        }

        private void btnInBaoCao_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng in báo cáo đang được phát triển.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnDong_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // View model classes
    public class ChuyenDiViewModel
    {
        public int IdChuyenDi { get; set; }
        public string MaHienThi { get; set; }
        public
