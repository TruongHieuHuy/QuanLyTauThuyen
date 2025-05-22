using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyTauThuyen.Views.NhatKyKhaiThac
{
    /// <summary>
    /// Interaction logic for ChiTietNhatKyKhaiThac.xaml
    /// </summary>
    public partial class ChiTietNhatKyKhaiThac : Window
    {
        private readonly ContextTauCaDb _context;
        private readonly int _idNhatKyKhaiThac;
        private QuanLyTauThuyen.Models.NhatKyKhaiThac _nhatKyKhaiThac;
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
                // Trong thực tế, cần truy vấn từ cơ sở dữ liệu
                // Hiện tại DbContext có thể chưa có thuộc tính NhatKyKhaiThacs, nên dùng mock data
                // _nhatKyKhaiThac = _context.NhatKyKhaiThacs.FirstOrDefault(nk => nk.IdNhatKyKhaiThac == _idNhatKyKhaiThac);
                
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
                
                // Hiển thị dữ liệu lên giao diện
                this.txtMaNhatKy.Text = _nhatKyKhaiThac.IdNhatKyKhaiThac.ToString();
                this.txtChuyenDi.Text = "Chuyến " + _idNhatKyKhaiThac.ToString(); // Thay bằng dữ liệu thực
                this.txtMaSoTau.Text = _nhatKyKhaiThac.MaSoTauGhiNhan;
                this.txtNguoiGhi.Text = "Nguyễn Văn A"; // Thay bằng dữ liệu thực
                this.txtThoiGianBatDau.Text = _nhatKyKhaiThac.ThoiGianBatDauKT.ToString("HH:mm dd/MM/yyyy");
                this.txtThoiGianKetThuc.Text = _nhatKyKhaiThac.ThoiGianKetThucKT.ToString("HH:mm dd/MM/yyyy");
                
                if (!string.IsNullOrEmpty(_nhatKyKhaiThac.ViDo) || !string.IsNullOrEmpty(_nhatKyKhaiThac.KinhDo))
                {
                    this.txtViTriKhaiThac.Text = $"Vĩ độ: {_nhatKyKhaiThac.ViDo}, Kinh độ: {_nhatKyKhaiThac.KinhDo}";
                    if (!string.IsNullOrEmpty(_nhatKyKhaiThac.MoTaViTriKhaiThac))
                    {
                        this.txtViTriKhaiThac.Text += $" - {_nhatKyKhaiThac.MoTaViTriKhaiThac}";
                    }
                }
                else if (!string.IsNullOrEmpty(_nhatKyKhaiThac.MoTaViTriKhaiThac))
                {
                    this.txtViTriKhaiThac.Text = _nhatKyKhaiThac.MoTaViTriKhaiThac;
                }
                else
                {
                    this.txtViTriKhaiThac.Text = "Không có thông tin";
                }

                var nguCuInfo = new List<string>();
                if (!string.IsNullOrEmpty(_nhatKyKhaiThac.NguCu))
                    nguCuInfo.Add(_nhatKyKhaiThac.NguCu);
                if (_nhatKyKhaiThac.SoLuongNguCuSuDung.HasValue)
                    nguCuInfo.Add($"Số lượng: {_nhatKyKhaiThac.SoLuongNguCuSuDung}");
                if (!string.IsNullOrEmpty(_nhatKyKhaiThac.DoSauNguCu))
                    nguCuInfo.Add($"Độ sâu: {_nhatKyKhaiThac.DoSauNguCu}");
                if (!string.IsNullOrEmpty(_nhatKyKhaiThac.DoDaiNguCu))
                    nguCuInfo.Add($"Độ dài: {_nhatKyKhaiThac.DoDaiNguCu}");

                this.txtNguCu.Text = nguCuInfo.Count > 0 ? string.Join(", ", nguCuInfo) : "Không có thông tin";
                this.txtThoiTiet.Text = !string.IsNullOrEmpty(_nhatKyKhaiThac.DieuKienThoiTiet) 
                    ? _nhatKyKhaiThac.DieuKienThoiTiet 
                    : "Không có thông tin";
                this.txtGhiChu.Text = !string.IsNullOrEmpty(_nhatKyKhaiThac.GhiChu) 
                    ? _nhatKyKhaiThac.GhiChu 
                    : "Không có ghi chú";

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
            // Mock data cho các mẻ khai thác
            // Trong thực tế, cần thay thế bằng dữ liệu từ database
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
            this.dgMeKhaiThac.ItemsSource = _meKhaiThacList;
            this.dgChiTietSanLuong.ItemsSource = _sanLuongList;
        }

        private void dgMeKhaiThac_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.dgMeKhaiThac.SelectedItem is MeKhaiThacViewModel selectedMe)
            {
                this.btnChiTietMe.IsEnabled = true;
                this.txtMeSelected.Text = $"Chi tiết mẻ: {selectedMe.MeThu}";
                
                _sanLuongList.Clear();
                foreach (var sanLuong in selectedMe.SanLuongLoai)
                {
                    _sanLuongList.Add(sanLuong);
                }
            }
            else
            {
                this.btnChiTietMe.IsEnabled = false;
                this.txtMeSelected.Text = "Chi tiết mẻ: [Chưa chọn]";
                _sanLuongList.Clear();
            }
        }

        private void btnChiTietMe_Click(object sender, RoutedEventArgs e)
        {
            // Hiện thông tin chi tiết của mẻ (có thể thực hiện trong một cửa sổ mới)
            if (this.dgMeKhaiThac.SelectedItem is MeKhaiThacViewModel selectedMe)
            {
                MessageBox.Show($"Chi tiết mẻ thứ {selectedMe.MeThu}\n" +
                                $"Thời điểm thả: {selectedMe.ThoiDiemTha:HH:mm dd/MM/yyyy}\n" +
                                $"Vị trí thả: {selectedMe.ViTriThaDisplay}\n" +
                                $"Thời điểm thu: {selectedMe.ThoiDiemThu:HH:mm dd/MM/yyyy}\n" +
                                $"Vị trí thu: {selectedMe.ViTriThuDisplay}\n" +
                                $"Tổng sản lượng: {selectedMe.TongSanLuong} KG",
                                "Chi tiết mẻ khai thác", MessageBoxButton.OK, MessageBoxImage.Information);
            }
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
        public string ViDoTha { get; set; }
        public string KinhDoTha { get; set; }
        public DateTime ThoiDiemThu { get; set; }
        public string ViDoThu { get; set; }
        public string KinhDoThu { get; set; }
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
        public string TenLoai { get; set; }
        public decimal SoLuong { get; set; }
        public string GhiChu { get; set; }
    }
}
