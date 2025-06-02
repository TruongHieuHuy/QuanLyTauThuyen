using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace QuanLyTauThuyen.Views.NhatKyKhaiThac
{
    /// <summary>
    /// Interaction logic for ChiTietNhatKyKhaiThac.xaml
    /// </summary>
    public partial class ChiTietNhatKyKhaiThac : Window
    {
        private readonly ContextTauCaDb _context;
        private readonly int _idNhatKyKhaiThac;
        private QuanLyTauThuyen.Models.NhatKyKhaiThac? _nhatKyKhaiThac; // Make nullable
        private ObservableCollection<MeKhaiThacViewModel> _meKhaiThacList = new();
        private ObservableCollection<SanLuongViewModel> _sanLuongList = new();

        public ChiTietNhatKyKhaiThac(int idNhatKyKhaiThac)
        {
            InitializeComponent();

            _context = App.DbContext ?? throw new InvalidOperationException("Không thể kết nối đến cơ sở dữ liệu");
            _idNhatKyKhaiThac = idNhatKyKhaiThac;

            LoadData();
            SetupDataBindings();
        }

        private void LoadData()
        {
            try
            {
                // Mock data cho nhật ký khai thác
                _nhatKyKhaiThac = new QuanLyTauThuyen.Models.NhatKyKhaiThac
                {
                    IdNhatKyKhaiThac = _idNhatKyKhaiThac,
                    MaSoTauGhiNhan = "TV-" + _idNhatKyKhaiThac.ToString("D4"),
                    ThoiGianBatDauKT = DateTime.Now.AddDays(-7),
                    ThoiGianKetThucKT = DateTime.Now.AddDays(-2),
                    ViDo = "10°45'30\"N",
                    KinhDo = "107°12'15\"E",
                    MoTaViTriKhaiThac = "Vùng biển Vũng Tàu",
                    NguCu = "Lưới rê",
                    SoLuongNguCuSuDung = 5,
                    DoSauNguCu = "15-20m",
                    DoDaiNguCu = "500m",
                    DieuKienThoiTiet = "Trời nắng, sóng nhỏ, gió nhẹ",
                    GhiChu = "Chuyến đánh bắt thành công, đạt sản lượng cao"
                };

                // Set DataContext for binding
                this.DataContext = _nhatKyKhaiThac;

                // Mock data cho các mẻ khai thác
                _meKhaiThacList.Clear();
                LoadMockData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadMockData()
        {
            _meKhaiThacList.Add(new MeKhaiThacViewModel
            {
                MeThu = 1,
                ThoiDiemTha = DateTime.Now.AddHours(-5),
                ViDoTha = "10°23'45\"N",
                KinhDoTha = "105°46'12\"E",
                ThoiDiemThu = DateTime.Now.AddHours(-3),
                ViDoThu = "10°25'30\"N",
                KinhDoThu = "105°48'24\"E",
                TongSanLuong = 350,
                SanLuongLoai = new List<SanLuongViewModel>
                {
                    new SanLuongViewModel { TenLoai = "Cá Ngừ", SoLuong = 120, GhiChu = "Thương phẩm" },
                    new SanLuongViewModel { TenLoai = "Cá Thu", SoLuong = 80, GhiChu = "" },
                    new SanLuongViewModel { TenLoai = "Cá Hồng", SoLuong = 150, GhiChu = "" }
                }
            });

            _meKhaiThacList.Add(new MeKhaiThacViewModel
            {
                MeThu = 2,
                ThoiDiemTha = DateTime.Now.AddHours(-2),
                ViDoTha = "10°26'15\"N",
                KinhDoTha = "105°49'30\"E",
                ThoiDiemThu = DateTime.Now.AddHours(-1),
                ViDoThu = "10°27'42\"N",
                KinhDoThu = "105°51'18\"E",
                TongSanLuong = 280,
                SanLuongLoai = new List<SanLuongViewModel>
                {
                    new SanLuongViewModel { TenLoai = "Cá Ngừ", SoLuong = 90, GhiChu = "Thương phẩm" },
                    new SanLuongViewModel { TenLoai = "Cá Mú", SoLuong = 70, GhiChu = "Loại 1" },
                    new SanLuongViewModel { TenLoai = "Cá Chỉ Vàng", SoLuong = 120, GhiChu = "" }
                }
            });
        }

        private void SetupDataBindings()
        {
            dgNhatKyKhaiThac.ItemsSource = _meKhaiThacList;
        }

        private void dgMeKhaiThac_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnChiTietMe_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnInNhatKy_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng in nhật ký đang được phát triển.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnDong_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // View model cho mẻ khai thác
    public class MeKhaiThacViewModel
    {
        public int MeThu { get; set; }
        public DateTime ThoiDiemTha { get; set; }
        public string ViDoTha { get; set; } = string.Empty;
        public string KinhDoTha { get; set; } = string.Empty;
        public DateTime ThoiDiemThu { get; set; }
        public string ViDoThu { get; set; } = string.Empty;
        public string KinhDoThu { get; set; } = string.Empty;
        public decimal TongSanLuong { get; set; }
        public List<SanLuongViewModel> SanLuongLoai { get; set; } = new List<SanLuongViewModel>();

        public string ViTriThaDisplay => $"{ViDoTha}, {KinhDoTha}";
        public string ViTriThuDisplay => $"{ViDoThu}, {KinhDoThu}";
        public string SanLuongLoaiDisplay
        {
            get
            {
                if (SanLuongLoai == null || SanLuongLoai.Count == 0)
                    return "Không có thông tin";

                var details = SanLuongLoai.Select(sl => $"{sl.TenLoai}: {sl.SoLuong} KG");
                return string.Join(", ", details);
            }
        }
    }

    // View model cho sản lượng từng loài
    public class SanLuongViewModel
    {
        public string TenLoai { get; set; } = string.Empty;
        public decimal SoLuong { get; set; }
        public string GhiChu { get; set; } = string.Empty;
    }
}
