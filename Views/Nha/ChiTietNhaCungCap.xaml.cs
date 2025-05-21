using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using System.Windows;

namespace QuanLyTauThuyen.Views.Nha
{
    public partial class ChiTietNhaCungCap : Window
    {
        private readonly ContextTauCaDb _contextdb;
        private readonly int _currentUserId;
        private readonly int? _idNCC;
        private readonly bool _isReadOnly;
        private NhaCungCap? _ncc;

        public ChiTietNhaCungCap(int currentUserId, ContextTauCaDb contextdb, int? idNCC = null, bool isReadOnly = false)
        {
            InitializeComponent();
            _contextdb = contextdb;
            _currentUserId = currentUserId;
            _idNCC = idNCC;
            _isReadOnly = isReadOnly;

            if (_idNCC.HasValue && _idNCC.Value > 0)
            {
                _ncc = _contextdb.NhaCungCaps.FirstOrDefault(x => x.IdNCC == _idNCC.Value && x.IdNguoiDung == _currentUserId);
                if (_ncc != null)
                {
                    txtIdNCC.Text = _ncc.IdNCC.ToString();
                    txtTenNCC.Text = _ncc.TenNCC;
                    txtSDT.Text = _ncc.SDTNCC;
                    txtEmail.Text = _ncc.EmailNCC;
                    txtDiaChi.Text = _ncc.DiaChiNCC;
                    txtGhiChu.Text = _ncc.GhiChuNCC;
                }
            }

            if (_isReadOnly)
            {
                txtTenNCC.IsReadOnly = true;
                txtSDT.IsReadOnly = true;
                txtEmail.IsReadOnly = true;
                txtDiaChi.IsReadOnly = true;
                txtGhiChu.IsReadOnly = true;
                btnSave.Visibility = Visibility.Collapsed;
            }
            else
            {
                btnSave.Visibility = Visibility.Visible;
            }

            btnCancel.Click += (s, e) => this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            errorTenNCC.Visibility = Visibility.Collapsed;
            

            var tenNCC = txtTenNCC.Text.Trim();
            if (string.IsNullOrEmpty(tenNCC))
            {
                errorTenNCC.Text = "Tên nhà cung cấp không được để trống";
                errorTenNCC.Visibility = Visibility.Visible;
                return;
            }

            // Validate Số điện thoại (Phone number)
            var sdt = txtSDT.Text.Trim();
            if (!string.IsNullOrEmpty(sdt))
            {
                // Simple phone validation: only digits, length 9-15 (customize as needed)
                if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^\d{9,11}$"))
                {
                    errorTenNCC.Text = "Số điện thoại không hợp lệ (chỉ nhập 10 số)";
                    errorTenNCC.Visibility = Visibility.Visible;
                    return;
                }
            }

            // Validate Email
            var email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    if (addr.Address != email)
                    {
                        errorTenNCC.Text = "Email không hợp lệ";
                        errorTenNCC.Visibility = Visibility.Visible;
                        return;
                    }
                }
                catch
                {
                    errorTenNCC.Text = "Email không hợp lệ";
                    errorTenNCC.Visibility = Visibility.Visible;
                    return;
                }
            }

            if (_idNCC.HasValue && _idNCC.Value > 0 && _ncc != null)
            {
                _ncc.TenNCC = tenNCC;
                _ncc.SDTNCC = txtSDT.Text.Trim();
                _ncc.EmailNCC = txtEmail.Text.Trim();
                _ncc.DiaChiNCC = txtDiaChi.Text.Trim();
                _ncc.GhiChuNCC = txtGhiChu.Text.Trim();
            }
            else
            {
                var newNCC = new NhaCungCap
                {
                    TenNCC = tenNCC,
                    SDTNCC = txtSDT.Text.Trim(),
                    EmailNCC = txtEmail.Text.Trim(),
                    DiaChiNCC = txtDiaChi.Text.Trim(),
                    GhiChuNCC = txtGhiChu.Text.Trim(),
                    IdNguoiDung = _currentUserId
                };
                _contextdb.NhaCungCaps.Add(newNCC);
            }

            _contextdb.SaveChanges();
            this.DialogResult = true;
            this.Close();
        }
    }
}
