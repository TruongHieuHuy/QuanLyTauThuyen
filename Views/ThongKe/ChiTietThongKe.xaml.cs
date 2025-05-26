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
        
        private void btnDong_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void cmbChuyenDi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}