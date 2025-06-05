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
        private ObservableCollection<ThuySan> _thuySanList = new();
        private ObservableCollection<QuanLyTauThuyen.Models.ChiTietNhatKyKhaiThac> _chiTietList = new();
        public readonly ContextTauCaDb _dbContext = new ContextTauCaDb(new Microsoft.EntityFrameworkCore.DbContextOptions<ContextTauCaDb>());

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
            btnLuuChiTiet.Click += btnLuuChiTiet_Click;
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

            btnLuuChiTiet.Click += btnLuuChiTiet_Click;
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

                _chiTietList.Clear();
                dgNhatKyKhaiThac.ItemsSource = _chiTietList;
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
                _chiTietList.Clear();
                if (_nhatKyKhaiThac.ChiTietNhatKyKhaiThacs != null && _nhatKyKhaiThac.ChiTietNhatKyKhaiThacs.Count > 0)
                {
                    foreach (var ct in _nhatKyKhaiThac.ChiTietNhatKyKhaiThacs)
                    {
                        _chiTietList.Add(new QuanLyTauThuyen.Models.ChiTietNhatKyKhaiThac
                        {
                            IdChiTietNhatKyKT = ct.IdChiTietNhatKyKT,
                            IdNhatKyKhaiThac = ct.IdNhatKyKhaiThac,
                            IdThuySan = ct.IdThuySan,
                            ThuySan = ct.ThuySan,
                            SoLuongUocTinh = ct.SoLuongUocTinh,
                            GhiChuChiTietSanLuong = ct.GhiChuChiTietSanLuong
                        });
                    }
                }
                dgNhatKyKhaiThac.ItemsSource = _chiTietList;

                DataContext = _nhatKyKhaiThac;

                LoadMockData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadChuyenDiList()
        {
            var chuyenDiList = _dbContext.ChuyenDis
                    .Include(c => c.ConTau)
                    .Where(c => c.ConTau != null && c.ConTau.IdNguoiDung == App.CurrentUserId)
                    .OrderByDescending(c => c.NgayXuatBen)
                    .ToList();


            cbChuyenDi.ItemsSource = chuyenDiList;
            cbChuyenDi.DisplayMemberPath = "IdChuyenDi";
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
            cbChuyenDi.SelectionChanged += cbChuyenDi_SelectionChanged;
        }

        // Auto-fill 
        private void cbChuyenDi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedChuyenDi = cbChuyenDi.SelectedItem as Models.ChuyenDi;
            if (selectedChuyenDi != null)
            {
                txtMaSoTauGhiNhan.Text = selectedChuyenDi.ConTau?.SoDangKy ?? "N/A";
            }
            else
            {
                txtMaSoTauGhiNhan.Text = string.Empty;
            }
        }

        private void LoadMockData()
        {
            // Mock data loading logic removed as _meKhaiThacList is no longer used.
        }

        private void btnLuuChiTiet_Click(object sender, RoutedEventArgs e)
        {
            var selectedThuySan = cbThuySan.SelectedItem as ThuySan;
            if (selectedThuySan == null)
            {
                MessageBox.Show("Vui lòng chọn loài thủy sản.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtSoLuongUocTinh.Text, out decimal soLuongUocTinh) || soLuongUocTinh <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng ước tính hợp lệ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Kiểm tra trùng loại thủy sản
            if (_chiTietList.Any(x => x.IdThuySan == selectedThuySan.IdThuySan))
            {
                MessageBox.Show("Loài thủy sản này đã được thêm.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            _chiTietList.Add(new QuanLyTauThuyen.Models.ChiTietNhatKyKhaiThac
            {
                IdThuySan = selectedThuySan.IdThuySan,
                ThuySan = selectedThuySan,
                SoLuongUocTinh = soLuongUocTinh,
                GhiChuChiTietSanLuong = txtGhiChuChiTietSanLuong.Text
            });
            dgNhatKyKhaiThac.Items.Refresh();
            cbThuySan.SelectedIndex = -1;
            txtSoLuongUocTinh.Text = string.Empty;
            txtGhiChuChiTietSanLuong.Text = string.Empty;
        }

        private void btnLuu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateForm())
                {
                    return;
                }
                var selectedChuyenDi = cbChuyenDi.SelectedItem as Models.ChuyenDi;
                var selectedNguoiDung = cbNguoiGhiNhatKy.SelectedItem as NguoiDung;
                if (selectedChuyenDi == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyến đi.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int soLuongNguCu = 0;
                int.TryParse(txtSoLuongNguCuSuDung.Text, out soLuongNguCu);
                if (_idNhatKyKhaiThac.HasValue)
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
                else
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
                    _context.SaveChanges();
                }
                // Xóa chi tiết cũ nếu sửa
                if (_idNhatKyKhaiThac.HasValue)
                {
                    var oldDetails = _context.ChiTietNhatKyKhaiThacs.Where(x => x.IdNhatKyKhaiThac == _nhatKyKhaiThac.IdNhatKyKhaiThac).ToList();
                    if (oldDetails.Any())
                        _context.ChiTietNhatKyKhaiThacs.RemoveRange(oldDetails);
                }
                // Lưu danh sách chi tiết mới
                foreach (var ct in _chiTietList)
                {
                    ct.IdNhatKyKhaiThac = _nhatKyKhaiThac.IdNhatKyKhaiThac;
                    ct.ThuySan = null; // Tránh lỗi EF tracking
                    _context.ChiTietNhatKyKhaiThacs.Add(ct);
                }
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

            if (_chiTietList.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một loại thủy sản.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void btnDong_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}