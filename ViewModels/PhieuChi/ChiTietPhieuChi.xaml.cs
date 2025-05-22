using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLyTauThuyen.Views
{
    public partial class ChiTietPhieuChi : Window
    {
        public ChiTietPhieuChi()
        {
            InitializeComponent();
        }

        // Validation for numeric input
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        // Add item to the expenditure list
        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            // Add logic to handle adding an item
            MessageBox.Show("Item added to the expenditure list.");
        }

        // Save the expenditure details
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Add logic to handle saving the expenditure
            MessageBox.Show("Expenditure details saved.");
        }

        // Cancel the operation
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Remove an item from the expenditure list
        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            // Add logic to handle removing an item
            MessageBox.Show("Item removed from the expenditure list.");
        }
    }
}