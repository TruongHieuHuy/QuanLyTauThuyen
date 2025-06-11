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
using System.Windows.Shapes;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views.Nha
{
    public partial class ChiTietNhaThuMua : Window
    {
        private readonly ContextTauCaDb _contextdb;
        private readonly int _currentUserId;
        private readonly int? _idNTM;
        private readonly bool _isReadOnly;
        private NhaThuMua? _ntm;

        public ChiTietNhaThuMua(int currentUserId, ContextTauCaDb contextdb, int? idNTM = null, bool isReadOnly = false)
        {
            InitializeComponent();
            _contextdb = contextdb;
            _currentUserId = currentUserId;
            _idNTM = idNTM;
            _isReadOnly = isReadOnly;

            if (_idNTM.HasValue && _idNTM.Value > 0)
            {
                _ntm = _contextdb.NhaThuMuas.FirstOrDefault(x => x.IdNTM == _idNTM.Value && x.IdNguoiDung == _currentUserId);
                if (_ntm != null)
                {
                    txtIdNTM.Text = _ntm.IdNTM.ToString();
                    txtTenNTM.Text = _ntm.TenNTM;
                    txtSDT.Text = _ntm.SDTNTM;
                    txtEmail.Text = _ntm.EmailNTM;
                    txtDiaChi.Text = _ntm.DiaChiNTM;
                    txtGhiChu.Text = _ntm.GhiChuNTM;
                }
            }

            if (_isReadOnly)
            {
                txtTenNTM.IsReadOnly = true;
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
            errorTenNTM.Visibility = Visibility.Collapsed;

            var tenNTM = txtTenNTM.Text.Trim();
            if (string.IsNullOrEmpty(tenNTM))
            {
                errorTenNTM.Text = "Tên nhà thu mua không được để trống";
                errorTenNTM.Visibility = Visibility.Visible;
                return;
            }

            // Validate Số điện thoại (Phone number)
            var sdt = txtSDT.Text.Trim();
            if (!string.IsNullOrEmpty(sdt))
            {
                // Simple phone validation: only digits, length 9-11 (customize as needed)
                if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^\d{9,11}$"))
                {
                    errorTenNTM.Text = "Số điện thoại không hợp lệ (chỉ nhập 10 số)";
                    errorTenNTM.Visibility = Visibility.Visible;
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
                        errorTenNTM.Text = "Email không hợp lệ";
                        errorTenNTM.Visibility = Visibility.Visible;
                        return;
                    }
                }
                catch
                {
                    errorTenNTM.Text = "Email không hợp lệ";
                    errorTenNTM.Visibility = Visibility.Visible;
                    return;
                }
            }

            if (_idNTM.HasValue && _idNTM.Value > 0 && _ntm != null)
            {
                _ntm.TenNTM = tenNTM;
                _ntm.SDTNTM = txtSDT.Text.Trim();
                _ntm.EmailNTM = txtEmail.Text.Trim();
                _ntm.DiaChiNTM = txtDiaChi.Text.Trim();
                _ntm.GhiChuNTM = txtGhiChu.Text.Trim();
            }
            else
            {
                var newNTM = new NhaThuMua
                {
                    TenNTM = tenNTM,
                    SDTNTM = txtSDT.Text.Trim(),
                    EmailNTM = txtEmail.Text.Trim(),
                    DiaChiNTM = txtDiaChi.Text.Trim(),
                    GhiChuNTM = txtGhiChu.Text.Trim(),
                    IdNguoiDung = _currentUserId
                };
                _contextdb.NhaThuMuas.Add(newNTM);
            }

            _contextdb.SaveChanges();
            this.DialogResult = true;
            this.Close();
        }
    }
}
