using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;

namespace QuanLyTauThuyen.Views
{
    /// <summary>
    /// Interaction logic for ChiTietChuyenDi.xaml
    /// </summary>
    public partial class ChiTietChuyenDi : Window
    {
        private readonly ContextTauCaDb _dbContext;
        private ObservableCollection<QuanLyTauThuyen.Models.ChiTietChuyenDi> _crewMembers;
        private ObservableCollection<QuanLyTauThuyen.Models.ThuyenVien> _availableCrewMembers;
        private List<QuanLyTauThuyen.Models.ConTau> _availableShips;
        private QuanLyTauThuyen.Models.ChuyenDi _trip;
        private bool _isEditMode;
        private int _currentUserId;

        public ChiTietChuyenDi()
        {
            InitializeComponent();
            _dbContext = App.DbContext ?? new ContextTauCaDb(new DbContextOptions<ContextTauCaDb>());
            _currentUserId = App.CurrentUserId;
            _trip = new QuanLyTauThuyen.Models.ChuyenDi
            {
                NgayXuatBen = DateTime.Now,
                TrangThaiChuyenDi = "Chưa bắt đầu",
                CreatedAt = DateTime.Now,
                LastModifiedAt = DateTime.Now,
                ChiTietChuyenDis = new List<QuanLyTauThuyen.Models.ChiTietChuyenDi>()
            };
            _isEditMode = false;
            _crewMembers = new ObservableCollection<QuanLyTauThuyen.Models.ChiTietChuyenDi>();
            
            InitializeData();
            SetupEventHandlers();
        }

        public ChiTietChuyenDi(QuanLyTauThuyen.Models.ChuyenDi trip)
        {
            InitializeComponent();
            _dbContext = App.DbContext ?? new ContextTauCaDb(new DbContextOptions<ContextTauCaDb>());
            _currentUserId = App.CurrentUserId;
            _trip = trip;
            _isEditMode = true;
            _crewMembers = new ObservableCollection<QuanLyTauThuyen.Models.ChiTietChuyenDi>(
                _dbContext.ChiTietChuyenDis
                    .Include(cd => cd.ThuyenVien)
                    .Where(cd => cd.IdChuyenDi == trip.IdChuyenDi)
                    .ToList()
            );
            
            InitializeData();
            LoadTripData();
            SetupEventHandlers();
        }

        private void InitializeData()
        {
            try
            {
                // Load ships owned by current user
                _availableShips = _dbContext.ConTaus
                    .Where(t => t.IdNguoiDung == _currentUserId)
                    .ToList();
                cboShip.ItemsSource = _availableShips;
                cboShip.DisplayMemberPath = "SoDangKy";
                cboShip.SelectedValuePath = "SoDangKy";

                // Load crew members
                LoadAvailableCrewMembers();
                
                // Set trip details DataGrid source
                dataGridDetailTrips.ItemsSource = _crewMembers;
                
                // Load crew roles
                LoadCrewRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAvailableCrewMembers()
        {
            // Get all crew members managed by current user
            var crewMembers = _dbContext.ThuyenViens
                .Include(tv => tv.ChucVu)
                .Where(tv => tv.IdNguoiDung_ThuyenVien == _currentUserId)
                .ToList();

            _availableCrewMembers = new ObservableCollection<QuanLyTauThuyen.Models.ThuyenVien>(crewMembers);
            cboCrewMember.ItemsSource = _availableCrewMembers;
            cboCrewMember.DisplayMemberPath = "HoTenThuyenVien";
            cboCrewMember.SelectedValuePath = "IdThuyenVien";
        }

        private void LoadCrewRoles()
        {
            var roles = new List<string>
            {
                "Thuyền trưởng",
                "Máy trưởng",
                "Thợ máy",
                "Thủy thủ",
                "Phụ bếp",
                "Y tế",
                "Khác"
            };
            cboRole.ItemsSource = roles;
        }

        private void LoadTripData()
        {
            if (_trip == null) return;

            // Basic trip info
            cboShip.SelectedValue = _trip.IdTau;
            txtDeparturePort.Text = _trip.CangXuatBen;
            txtArrivalPort.Text = _trip.CangCapBen;
            dpDepartureDate.SelectedDate = _trip.NgayXuatBen;
            dpArrivalDate.SelectedDate = _trip.NgayCapBen;
            txtNotes.Text = _trip.GhiChuChuyenDi;
            
            // Update crew members DataGrid
            dataGridDetailTrips.ItemsSource = _crewMembers;
        }

        private void SetupEventHandlers()
        {
            btnAddCrewMember.Click += BtnAddCrewMember_Click;
            btnEditCrewMember.Click += BtnEditCrewMember_Click;
            btnDeleteCrewMember.Click += BtnDeleteCrewMember_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnAddCrewMember_Click(object sender, RoutedEventArgs e)
        {
            if (cboCrewMember.SelectedItem is not QuanLyTauThuyen.Models.ThuyenVien selectedCrew)
            {
                MessageBox.Show("Vui lòng chọn thuyền viên để thêm.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cboRole.Text))
            {
                MessageBox.Show("Vui lòng chọn vai trò cho thuyền viên.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check if this crew member is already in the list
            if (_crewMembers.Any(c => c.IdThuyenVien == selectedCrew.IdThuyenVien))
            {
                MessageBox.Show("Thuyền viên này đã được thêm vào chuyến đi.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check if trying to add another captain when one already exists
            if (cboRole.Text == "Thuyền trưởng" && _crewMembers.Any(c => c.VaiTroTrongChuyen == "Thuyền trưởng"))
            {
                MessageBox.Show("Chuyến đi đã có một thuyền trưởng. Không thể thêm thuyền trưởng khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newCrewDetail = new QuanLyTauThuyen.Models.ChiTietChuyenDi
            {
                IdChuyenDi = _trip.IdChuyenDi,
                IdThuyenVien = selectedCrew.IdThuyenVien,
                ThuyenVien = selectedCrew,
                VaiTroTrongChuyen = cboRole.Text
            };

            _crewMembers.Add(newCrewDetail);
            
            // If this is the captain, update trip's captain ID
            if (cboRole.Text == "Thuyền trưởng")
            {
                _trip.IdThuyenTruong = selectedCrew.IdThuyenVien;
                _trip.ThuyenTruong = selectedCrew;
            }
            
            // Clear selections
            cboCrewMember.SelectedIndex = -1;
            cboRole.SelectedIndex = -1;
        }

        private void BtnEditCrewMember_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridDetailTrips.SelectedItem is not QuanLyTauThuyen.Models.ChiTietChuyenDi selectedCrewDetail)
            {
                MessageBox.Show("Vui lòng chọn thuyền viên để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cboCrewMember.SelectedItem is not QuanLyTauThuyen.Models.ThuyenVien selectedCrew)
            {
                cboCrewMember.SelectedValue = selectedCrewDetail.IdThuyenVien;
            }

            if (string.IsNullOrEmpty(cboRole.Text))
            {
                cboRole.Text = selectedCrewDetail.VaiTroTrongChuyen;
            }

            // Remove the selected item from the collection
            _crewMembers.Remove(selectedCrewDetail);

            // Create a new detail with updated information
            var updatedCrewDetail = new QuanLyTauThuyen.Models.ChiTietChuyenDi
            {
                IdChiTietChuyenDi = selectedCrewDetail.IdChiTietChuyenDi,
                IdChuyenDi = _trip.IdChuyenDi,
                IdThuyenVien = (cboCrewMember.SelectedItem as QuanLyTauThuyen.Models.ThuyenVien)?.IdThuyenVien ?? selectedCrewDetail.IdThuyenVien,
                ThuyenVien = cboCrewMember.SelectedItem as QuanLyTauThuyen.Models.ThuyenVien ?? selectedCrewDetail.ThuyenVien,
                VaiTroTrongChuyen = cboRole.Text
            };

            _crewMembers.Add(updatedCrewDetail);
            
            // If this is the captain, update trip's captain ID
            if (cboRole.Text == "Thuyền trưởng")
            {
                _trip.IdThuyenTruong = updatedCrewDetail.IdThuyenVien;
                _trip.ThuyenTruong = updatedCrewDetail.ThuyenVien;
            }
            else if (selectedCrewDetail.VaiTroTrongChuyen == "Thuyền trưởng" && cboRole.Text != "Thuyền trưởng")
            {
                _trip.IdThuyenTruong = null;
                _trip.ThuyenTruong = null;
            }
            
            cboCrewMember.SelectedIndex = -1;
            cboRole.SelectedIndex = -1;
        }

        private void BtnDeleteCrewMember_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridDetailTrips.SelectedItem is not QuanLyTauThuyen.Models.ChiTietChuyenDi selectedCrewDetail)
            {
                MessageBox.Show("Vui lòng chọn thuyền viên để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ask for confirmation
            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa thuyền viên này khỏi chuyến đi?",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                // If deleting the captain, reset the trip's captain ID
                if (selectedCrewDetail.VaiTroTrongChuyen == "Thuyền trưởng")
                {
                    _trip.IdThuyenTruong = null;
                    _trip.ThuyenTruong = null;
                }
                
                _crewMembers.Remove(selectedCrewDetail);
            }
        }

        private bool ValidateTrip()
        {
            // Check if ship is selected
            if (cboShip.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn tàu cho chuyến đi.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Check if departure port is set
            if (string.IsNullOrWhiteSpace(txtDeparturePort.Text))
            {
                MessageBox.Show("Vui lòng nhập cảng xuất bến.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDeparturePort.Focus();
                return false;
            }

            // Check if departure date is set
            if (!dpDepartureDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Vui lòng chọn ngày xuất bến.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpDepartureDate.Focus();
                return false;
            }

            // Check if arrival date is set and valid
            if (dpArrivalDate.SelectedDate.HasValue)
            {
                if (dpArrivalDate.SelectedDate.Value < dpDepartureDate.SelectedDate.Value)
                {
                    MessageBox.Show("Ngày cập bến không được nhỏ hơn ngày xuất bến.", "Lỗi dữ liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpArrivalDate.Focus();
                    return false;
                }
            }

            // Check crew requirements
            bool hasCaptain = _crewMembers.Any(c => c.ThuyenVien?.ChucVu?.TenChucVu == "Thuyền trưởng");
            bool hasChiefEngineer = _crewMembers.Any(c => c.VaiTroTrongChuyen == "Máy trưởng");

            if (!hasCaptain)
            {
                MessageBox.Show("Chuyến đi phải có ít nhất một thuyền viên có chức vụ Thuyền trưởng.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!hasChiefEngineer)
            {
                MessageBox.Show("Chuyến đi phải có ít nhất một máy trưởng.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate role selection for all crew members
                foreach (var crew in _crewMembers)
                {
                    if (string.IsNullOrWhiteSpace(crew.VaiTroTrongChuyen))
                    {
                        MessageBox.Show("Tất cả thuyền viên phải có vai trò trong chuyến đi.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Update trip with form data
                // Fix: Use SelectedValuePath = "IdTau" and cast to int, or get the selected ship object and use its IdTau
                int? selectedShipId = null;
                if (cboShip.SelectedItem is QuanLyTauThuyen.Models.ConTau selectedShip)
                {
                    selectedShipId = selectedShip.IdTau;
                }
                else if (cboShip.SelectedValue is int idTau)
                {
                    selectedShipId = idTau;
                }
                else if (int.TryParse(cboShip.SelectedValue?.ToString(), out int parsedIdTau))
                {
                    selectedShipId = parsedIdTau;
                }

                if (selectedShipId == null)
                {
                    MessageBox.Show("Vui lòng chọn tàu cho chuyến đi.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _trip.IdTau = selectedShipId.Value;
                _trip.CangXuatBen = txtDeparturePort.Text;
                _trip.CangCapBen = txtArrivalPort.Text;
                _trip.NgayXuatBen = dpDepartureDate.SelectedDate;
                _trip.NgayCapBen = dpArrivalDate.SelectedDate;
                _trip.GhiChuChuyenDi = txtNotes.Text;
                _trip.LastModifiedAt = DateTime.Now;

                // Validate trip data
                if (!ValidateTrip())
                {
                    return;
                }

                using (var transaction = _dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        if (!_isEditMode)
                        {
                            // Add new trip
                            _dbContext.ChuyenDis.Add(_trip);
                            _dbContext.SaveChanges();

                            // Add crew details with the newly created trip ID
                            foreach (var crewDetail in _crewMembers)
                            {
                                crewDetail.IdChuyenDi = _trip.IdChuyenDi;
                                _dbContext.ChiTietChuyenDis.Add(crewDetail);
                            }
                        }
                        else
                        {
                            // Update existing trip
                            _dbContext.ChuyenDis.Update(_trip);

                            var existingCrewDetails = _dbContext.ChiTietChuyenDis
                                .Where(cd => cd.IdChuyenDi == _trip.IdChuyenDi)
                                .ToList();

                            _dbContext.ChiTietChuyenDis.RemoveRange(existingCrewDetails);

                            foreach (var crewDetail in _crewMembers)
                            {
                                _dbContext.ChiTietChuyenDis.Add(crewDetail);
                            }
                        }

                        _dbContext.SaveChanges();
                        transaction.Commit();

                        DialogResult = true;
                        Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Lỗi khi lưu dữ liệu: {ex.Message}", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void DataGridDetailTrips_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridDetailTrips.SelectedItem is QuanLyTauThuyen.Models.ChiTietChuyenDi selectedDetail)
            {
                // Fill the form with the selected crew member's details
                cboCrewMember.SelectedValue = selectedDetail.IdThuyenVien;
                cboRole.Text = selectedDetail.VaiTroTrongChuyen;
            }
        }
    }
}
