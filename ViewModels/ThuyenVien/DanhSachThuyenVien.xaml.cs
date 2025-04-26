using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachThuyenVien : Page
    {
        public readonly ContextTauCaDb _dbContext;

        public DanhSachThuyenVien()
        {
            InitializeComponent();
        }
    }
}