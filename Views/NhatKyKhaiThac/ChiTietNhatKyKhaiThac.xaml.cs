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
        private readonly int? _idNhatKyKhaiThac;
        private readonly Models.ChuyenDi? _chuyenDi;
        private readonly bool _isReadOnly;
        private QuanLyTauThuyen.Models.NhatKyKhaiThac? _nhatKyKhaiThac;
        private ObservableCollection<MeKhaiThacViewModel> _meKhaiThacList = new();
        private ObservableCollection<ThuySan> _thuySanList = new();

        // Constructor for creating a new logbook from a specific trip
        public ChiTietNhatKyKhaiThac(Models.ChuyenDi chuyenDi)
        {
            InitializeComponent();

            _context = App.DbContext ?? throw new InvalidOperationException("Không thể kết nối đến cơ sở dữ liệu");
            _chuyenDi = chuyenDi;
            _idNhatKyKhaiThac = null;
            _isReadOnly = false;

            Title = "Tạo Nhật Ký Khai Thác";
            LoadDataForNewLogbook();
            SetupEventHandlers();
        }

        // Constructor for editing an existing logbook
        public ChiTietNhatKyKhaiThac(int idNhatKyKhaiThac, bool isReadOnly = false)
        {
            InitializeComponent();

            _context = App.DbContext ?? throw new InvalidOperationException("Không thể kết nối đến cơ sở dữ liệu");
            _idNhatKyKhaiThac = idNhatKyKhaiThac;
            _isReadOnly = isReadOnly;

            Title = _isReadOnly ? "Xem Chi Tiết Nhật Ký Khai Thác" : "Chỉnh Sửa Nhật Ký Khai Thác";
            LoadExistingLogbook();
            SetupEventHandlers();

            if (_isReadOnly)
            {
                SetReadOnlyMode();
            }
        }

        private void LoadDataForNewLogbook()
        {
            try
            {
                // Create a new NhatKyKhaiThac instance
                _nhatKyKhaiThac = new QuanLyTauThuyen.Models.NhatKyKhaiThac
                {
                    IdChuyenDi = _chuyenDi.IdChuyenDi,
                    MaSoTauGhiNhan = _chuyenDi.ConTau?.SoDangKy ?? "N/A",
                    ThoiGianBatDauKT = DateTime.Now,
                    ThoiGianKetThucKT = DateTime.Now.AddHours(1),
                    NgayGioGhiNhatKy = DateTime.Now,
                    IdNguoiGhiNhatKy = App.CurrentUserId
                };

                // Load lookup data
                LoadChuyenDiList();
                LoadNguoiDungList();
                LoadThuySanList();

                // Set default values in the form
                dpThoiGianBatDauKT.SelectedDate = _nhatKyKhaiThac.ThoiGianBatDauKT;
                dpThoiGianKetThucKT.SelectedDate = _nhatKyKhaiThac.ThoiGianKetThucKT;
                dpNgayGioGhiNhatKy.SelectedDate = _nhatKyKhaiThac.NgayGioGhiNhatKy;
                txtMaSoTauGhiNhan.Text = _nhatKyKhaiThac.MaSoTauGhiNhan;

                // Select the current ChuyenDi and User in ComboBoxes
                SelectComboBoxItemById(cbChuyenDi, _chuyenDi.IdChuyenDi);
                SelectComboBoxItemById(cbNguoiGhiNhatKy, App.CurrentUserId);

                DataContext = _nhatKyKhaiThac;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadExistingLogbook()
        {
            try
            {
                // Load the existing NhatKyKhaiThac
                _nhatKyKhaiThac = _context.Set<QuanLyTauThuyen.Models.NhatKyKhaiThac>()
                    .Include(nk => nk.ChuyenDi)
                    .Include(nk => nk.NguoiGhiNhatKy)
                    .Include(nk => nk.ChiTietNhatKyKhaiThacs)
                    .ThenInclude(ct => ct.ThuySan)
                    .FirstOrDefault(nk => nk.IdNhatKyKhaiThac == _idNhatKyKhaiThac);

                if (_nhatKyKhaiThac == null)
                {
                    MessageBox.Show("Không tìm thấy nhật ký khai thác.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                    return;
                }

                // Load lookup data
                LoadChuyenDiList();
                LoadNguoiDungList();
                LoadThuySanList();

                // Populate form fields
                dpThoiGianBatDauKT.SelectedDate = _nhatKyKhaiThac.ThoiGianBatDauKT;
                dpThoiGianKetThucKT.SelectedDate = _nhatKyKhaiThac.ThoiGianKetThucKT;
                dpNgayGioGhiNhatKy.SelectedDate = _nhatKyKhaiThac.NgayGioGhiNhatKy;
                txtMaSoTauGhiNhan.Text = _nhatKyKhaiThac.MaSoTauGhiNhan;
                txtKinhDo.Text = _nhatKyKhaiThac.KinhDo;
                txtViDo.Text = _nhatKyKhaiThac.ViDo;
                txtMoTaViTriKhaiThac.Text = _nhatKyKhaiThac.MoTaViTriKhaiThac;
                txtNguCu.Text = _nhatKyKhaiThac.NguCu;
                txtSoLuongNguCuSuDung.Text = _nhatKyKhaiThac.SoLuongNguCuSuDung?.ToString();
                txtDoSauNguCu.Text = _nhatKyKhaiThac.DoSauNguCu;
                txtDoDaiNguCu.Text = _nhatKyKhaiThac.DoDaiNguCu;
                txtDieuKienThoiTiet.Text = _nhatKyKhaiThac.DieuKienThoiTiet;
                txtGhiChu.Text = _nhatKyKhaiThac.GhiChu;

                // Select the related ChuyenDi and User in ComboBoxes
                SelectComboBoxItemById(cbChuyenDi, _nhatKyKhaiThac.IdChuyenDi);
                SelectComboBoxItemById(cbNguoiGhiNhatKy, _nhatKyKhaiThac.IdNguoiGhiNhatKy ?? App.CurrentUserId);

                // Load detail data (chi tiết nhật ký)
                if (_nhatKyKhaiThac.ChiTietNhatKyKhaiThacs != null && _nhatKyKhaiThac.ChiTietNhatKyKhaiThacs.Count > 0)
                {
                    var firstDetail = _nhatKyKhaiThac.ChiTietNhatKyKhaiThacs.FirstOrDefault();
                    if (firstDetail != null)
                    {
                        SelectComboBoxItemById(cbThuySan, firstDetail.IdThuySan);
                        txtSoLuongUocTinh.Text = firstDetail.SoLuongUocTinh.ToString();
                        txtGhiChuChiTietSanLuong.Text = firstDetail.GhiChuChiTietSanLuong;
                    }
                }

                DataContext = _nhatKyKhaiThac;

                // Load mock data for mẻ khai thác (to be replaced with real data in future)
                LoadMockData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadChuyenDiList()
        {
            var chuyenDiList = _context.ChuyenDis
                .Where(cd => cd.TrangThaiChuyenDi == "Đang đi" || cd.TrangThaiChuyenDi == "Đã hoàn thành")
                .OrderByDescending(cd => cd.NgayXuatBen)
                .ToList();

            cbChuyenDi.ItemsSource = chuyenDiList;
            cbChuyenDi.DisplayMemberPath = "SoChuyenDiTrongNam";
            cbChuyenDi.SelectedValuePath = "IdChuyenDi";
        }

        private void LoadNguoiDungList()
        {
            var nguoiDungList = _context.NguoiDungs
                .Where(nd => nd.TrangThai)
                .OrderBy(nd => nd.HoTen)
                .ToList();

            cbNguoiGhiNhatKy.ItemsSource = nguoiDungList;
            cbNguoiGhiNhatKy.DisplayMemberPath = "HoTen";
            cbNguoiGhiNhatKy.SelectedValuePath = "IdNguoiDung";
        }

        private void LoadThuySanList()
        {
            _thuySanList.Clear();
            var thuySanList = _context.Set<ThuySan>().ToList();
            
            foreach (var thuySan in thuySanList)
            {
                _thuySanList.Add(thuySan);
            }

            cbThuySan.ItemsSource = _thuySanList;
            cbThuySan.DisplayMemberPath = "TenThuySan";
            cbThuySan.SelectedValuePath = "IdThuySan";
        }

        private void SelectComboBoxItemById(ComboBox comboBox, int id)
        {
            if (comboBox.ItemsSource == null) return;

            foreach (var item in comboBox.ItemsSource)
            {
                var propertyInfo = item.GetType().GetProperty(comboBox.SelectedValuePath);
                if (propertyInfo != null)
                {
                    var value = propertyInfo.GetValue(item);
                    if (value != null && (int)value == id)
                    {
                        comboBox.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void SetReadOnlyMode()
        {
            // Disable all input fields
            cbChuyenDi.IsEnabled = false;
            txtMaSoTauGhiNhan.IsReadOnly = true;
            dpThoiGianBatDauKT.IsEnabled = false;
            dpThoiGianKetThucKT.IsEnabled = false;
            txtKinhDo.IsReadOnly = true;
            txtViDo.IsReadOnly = true;
            txtMoTaViTriKhaiThac.IsReadOnly = true;
            txtNguCu.IsReadOnly = true;
            txtSoLuongNguCuSuDung.IsReadOnly = true;
            txtDoSauNguCu.IsReadOnly = true;
            txtDoDaiNguCu.IsReadOnly = true;
            txtDieuKienThoiTiet.IsReadOnly = true;
            txtGhiChu.IsReadOnly = true;
            cbNguoiGhiNhatKy.IsEnabled = false;
            dpNgayGioGhiNhatKy.IsEnabled = false;
            cbThuySan.IsEnabled = false;
            txtSoLuongUocTinh.IsReadOnly = true;
            txtGhiChuChiTietSanLuong.IsReadOnly = true;

            // Hide Save button
            btnLuu.Visibility = Visibility.Collapsed;
        }

        private void SetupEventHandlers()
        {
            btnLuu.Click += btnLuu_Click;
            btnDong.Click += btnDong_Click;
        }

        private void LoadMockData()
        {
            _meKhaiThacList.Clear();
            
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
            
            // Set up the data binding for the DataGrid
            dgNhatKyKhaiThac.ItemsSource = _meKhaiThacList;
        }

        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate form
                if (!ValidateForm())
                {
                    return;
                }

                // Get selected values
                var selectedChuyenDi = cbChuyenDi.SelectedItem as Models.ChuyenDi;
                var selectedNguoiDung = cbNguoiGhiNhatKy.SelectedItem as NguoiDung;
                var selectedThuySan = cbThuySan.SelectedItem as ThuySan;

                if (selectedChuyenDi == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyến đi.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Parse form values
                int soLuongNguCu = 0;
                int.TryParse(txtSoLuongNguCuSuDung.Text, out soLuongNguCu);

                decimal soLuongUocTinh = 0;
                if (!decimal.TryParse(txtSoLuongUocTinh.Text, out soLuongUocTinh) && selectedThuySan != null)
                {
                    MessageBox.Show("Vui lòng nhập số lượng ước tính hợp lệ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create or update NhatKyKhaiThac
                if (_idNhatKyKhaiThac.HasValue) // Update existing
                {
                    if (_nhatKyKhaiThac != null)
                    {
                        _nhatKyKhaiThac.IdChuyenDi = selectedChuyenDi.IdChuyenDi;
                        _nhatKyKhaiThac.MaSoTauGhiNhan = txtMaSoTauGhiNhan.Text;
                        _nhatKyKhaiThac.ThoiGianBatDauKT = dpThoiGianBatDauKT.SelectedDate ?? DateTime.Now;
                        _nhatKyKhaiThac.ThoiGianKetThucKT = dpThoiGianKetThucKT.SelectedDate ?? DateTime.Now;
                        _nhatKyKhaiThac.KinhDo = txtKinhDo.Text;
                        _nhatKyKhaiThac.ViDo = txtViDo.Text;
                        _nhatKyKhaiThac.MoTaViTriKhaiThac = txtMoTaViTriKhaiThac.Text;
                        _nhatKyKhaiThac.NguCu = txtNguCu.Text;
                        _nhatKyKhaiThac.SoLuongNguCuSuDung = soLuongNguCu;
                        _nhatKyKhaiThac.DoSauNguCu = txtDoSauNguCu.Text;
                        _nhatKyKhaiThac.DoDaiNguCu = txtDoDaiNguCu.Text;
                        _nhatKyKhaiThac.DieuKienThoiTiet = txtDieuKienThoiTiet.Text;
                        _nhatKyKhaiThac.GhiChu = txtGhiChu.Text;
                        _nhatKyKhaiThac.IdNguoiGhiNhatKy = selectedNguoiDung?.IdNguoiDung;
                        _nhatKyKhaiThac.NgayGioGhiNhatKy = dpNgayGioGhiNhatKy.SelectedDate ?? DateTime.Now;

                        _context.Update(_nhatKyKhaiThac);
                    }
                }
                else // Create new
                {
                    _nhatKyKhaiThac = new QuanLyTauThuyen.Models.NhatKyKhaiThac
                    {
                        IdChuyenDi = selectedChuyenDi.IdChuyenDi,
                        MaSoTauGhiNhan = txtMaSoTauGhiNhan.Text,
                        ThoiGianBatDauKT = dpThoiGianBatDauKT.SelectedDate ?? DateTime.Now,
                        ThoiGianKetThucKT = dpThoiGianKetThucKT.SelectedDate ?? DateTime.Now,
                        KinhDo = txtKinhDo.Text,
                        ViDo = txtViDo.Text,
                        MoTaViTriKhaiThac = txtMoTaViTriKhaiThac.Text,
                        NguCu = txtNguCu.Text,
                        SoLuongNguCuSuDung = soLuongNguCu,
                        DoSauNguCu = txtDoSauNguCu.Text,
                        DoDaiNguCu = txtDoDaiNguCu.Text,
                        DieuKienThoiTiet = txtDieuKienThoiTiet.Text,
                        GhiChu = txtGhiChu.Text,
                        IdNguoiGhiNhatKy = selectedNguoiDung?.IdNguoiDung,
                        NgayGioGhiNhatKy = dpNgayGioGhiNhatKy.SelectedDate ?? DateTime.Now
                    };

                    _context.Add(_nhatKyKhaiThac);
                    _context.SaveChanges(); // Save to get the ID
                }

                // Add or update ChiTietNhatKyKhaiThac
                if (selectedThuySan != null && soLuongUocTinh > 0)
                {
                    if (_idNhatKyKhaiThac.HasValue)
                    {
                        // Check if a detail for this ThuySan already exists
                        var existingDetail = _context.ChiTietNhatKyKhaiThacs
                            .FirstOrDefault(ct => ct.IdNhatKyKhaiThac == _nhatKyKhaiThac.IdNhatKyKhaiThac && 
                                                ct.IdThuySan == selectedThuySan.IdThuySan);

                        if (existingDetail != null)
                        {
                            // Update existing detail
                            existingDetail.SoLuongUocTinh = soLuongUocTinh;
                            existingDetail.GhiChuChiTietSanLuong = txtGhiChuChiTietSanLuong.Text;
                            _context.Update(existingDetail);
                        }
                        else
                        {
                            // Add new detail
                            var newDetail = new Models.ChiTietNhatKyKhaiThac
                            {
                                IdNhatKyKhaiThac = _nhatKyKhaiThac.IdNhatKyKhaiThac,
                                IdThuySan = selectedThuySan.IdThuySan,
                                SoLuongUocTinh = soLuongUocTinh,
                                GhiChuChiTietSanLuong = txtGhiChuChiTietSanLuong.Text
                            };
                            _context.Add(newDetail);
                        }
                    }
                    else
                    {
                        // Add new detail for a new logbook
                        var newDetail = new Models.ChiTietNhatKyKhaiThac
                        {
                            IdNhatKyKhaiThac = _nhatKyKhaiThac.IdNhatKyKhaiThac,
                            IdThuySan = selectedThuySan.IdThuySan,
                            SoLuongUocTinh = soLuongUocTinh,
                            GhiChuChiTietSanLuong = txtGhiChuChiTietSanLuong.Text
                        };
                        _context.Add(newDetail);
                    }
                }

                // Save changes
                _context.SaveChanges();

                MessageBox.Show("Đã lưu nhật ký khai thác thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu nhật ký khai thác: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            if (cbChuyenDi.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn chuyến đi.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMaSoTauGhiNhan.Text))
            {
                MessageBox.Show("Vui lòng nhập mã số tàu ghi nhận.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpThoiGianBatDauKT.SelectedDate == null)
            {
                MessageBox.Show("Vui lòng chọn thời gian bắt đầu khai thác.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpThoiGianKetThucKT.SelectedDate == null)
            {
                MessageBox.Show("Vui lòng chọn thời gian kết thúc khai thác.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (dpThoiGianBatDauKT.SelectedDate > dpThoiGianKetThucKT.SelectedDate)
            {
                MessageBox.Show("Thời gian kết thúc phải sau thời gian bắt đầu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void btnDong_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void SetupDataBindings()
        {
            if (_nhatKyKhaiThac != null)
            {
                DataContext = _nhatKyKhaiThac;
            }
        }

        private void dgMeKhaiThac_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Handle selection if needed
        }

        private void btnChiTietMe_Click(object sender, RoutedEventArgs e)
        {
            // Handle click if needed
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
