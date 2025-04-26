using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;

namespace QuanLyTauThuyen.Views
{
    public partial class DanhSachTau : Page
    {
        private readonly ContextTauCaDb _dbContext;
        private ConTau _selectedBoat;

        public DanhSachTau()
        {
            InitializeComponent();
        }
    }
}