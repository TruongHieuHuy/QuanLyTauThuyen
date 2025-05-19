using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyTauThuyen.Data;
using QuanLyTauThuyen.Models;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Views.Nha;

namespace QuanLyTauThuyen.Views
{
    /// <summary>
    /// Interaction logic for NhaThuMua.xaml
    /// </summary>
    public partial class NhaThuMua : Window
    {
        private readonly ContextTauCaDb _dbContext;
        
        public NhaThuMua()
        {
            InitializeComponent();
            _dbContext = App.DbContext;
            LoadData();
            
            // Register event handlers
            btnSearch.Click += BtnSearch_Click;
            btnAdd.Click += BtnAdd_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnClose.Click += BtnClose_Click;
            
            // Register DataGrid row-level button events
            dgNhaThuMua.LoadingRow += DgNhaThuMua_LoadingRow;
        }
        
        private void LoadData()
        {
            try
            {
                var nhaThuMuas = _dbContext.NhaThuMuas
                    .Select(ntm => new
                    {
                        ntm.IdNTM,
                        ntm.TenNTM,
                        SDT = ntm.SDTNTM,
                        DiaChi = ntm.DiaChiNTM,
                        Email = ntm.EmailNTM,
                        GhiChu = ntm.GhiChuNTM
                    })
                    .ToList();
                
                dgNhaThuMua.ItemsSource = nhaThuMuas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"L?i khi t?i d? li?u: {ex.Message}", "L?i", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();
            
            if (string.IsNullOrEmpty(searchText))
            {
                LoadData();
                return;
            }
            
            try
            {
                var filteredList = _dbContext.NhaThuMuas
                    .Where(ntm => 
                        ntm.TenNTM.ToLower().Contains(searchText) ||
                        (ntm.SDTNTM != null && ntm.SDTNTM.ToLower().Contains(searchText)) ||
                        (ntm.DiaChiNTM != null && ntm.DiaChiNTM.ToLower().Contains(searchText)) ||
                        (ntm.EmailNTM != null && ntm.EmailNTM.ToLower().Contains(searchText)))
                    .Select(ntm => new
                    {
                        ntm.IdNTM,
                        ntm.TenNTM,
                        SDT = ntm.SDTNTM,
                        DiaChi = ntm.DiaChiNTM,
                        Email = ntm.EmailNTM,
                        GhiChu = ntm.GhiChuNTM
                    })
                    .ToList();
                
                dgNhaThuMua.ItemsSource = filteredList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"L?i khi tìm ki?m: {ex.Message}", "L?i", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            //turn to ThenNhaThuMua.xaml
            var addWindow = new ThemNhaThuMua();


        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
        
        }
        
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int id)
            {
                var nhaThuMua = _dbContext.NhaThuMuas
                    .Include(ntm => ntm.PhieuThus)
                    .FirstOrDefault(ntm => ntm.IdNTM == id);
                
                if (nhaThuMua == null)
                {
                    MessageBox.Show("Không tìm th?y nhà thu mua!", "L?i", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                // Ki?m tra xem nhà thu mua có liên quan ??n phi?u thu nào không
                if (nhaThuMua.PhieuThus.Any())
                {
                    MessageBox.Show("Không th? xóa nhà thu mua này vì ?ã có d? li?u liên quan ??n phi?u thu!",
                        "C?nh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                var result = MessageBox.Show($"B?n có ch?c ch?n mu?n xóa nhà thu mua '{nhaThuMua.TenNTM}'?",
                    "Xác nh?n xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _dbContext.NhaThuMuas.Remove(nhaThuMua);
                        _dbContext.SaveChanges();
                        LoadData();
                        MessageBox.Show("Xóa nhà thu mua thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"L?i khi xóa nhà thu mua: {ex.Message}", "L?i", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        
        private void DgNhaThuMua_LoadingRow(object sender, DataGridRowEventArgs e)
        {
          
        }
       
    }
}