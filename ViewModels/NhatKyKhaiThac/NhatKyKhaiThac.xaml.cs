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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLyTauThuyen.Views
{
    /// <summary>
    /// Interaction logic for NhatKyKhaiThac.xaml
    /// </summary>
    public partial class NhatKyKhaiThac : Page
    {
        public NhatKyKhaiThac()
        {
            InitializeComponent();
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (textBox.Foreground == System.Windows.Media.Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                // Determine placeholder text based on the textbox's initial text
                string placeholderText = "";
                
                if (textBox.Tag != null)
                {
                    placeholderText = textBox.Tag.ToString();
                }
                else if (textBox.Name.Contains("ViDo"))
                {
                    placeholderText = "Vĩ độ";
                }
                else if (textBox.Name.Contains("KinhDo"))
                {
                    placeholderText = "Kinh độ";
                }
                else
                {
                    // Default placeholder or get from initial text
                    placeholderText = textBox.Text.Length > 0 ? textBox.Text : "Nhập thông tin";
                }
                
                textBox.Text = placeholderText;
                textBox.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void ThemLoaiButton_Click(object sender, RoutedEventArgs e)
        {
            // Implement your functionality here
        }

        private void ThemMeKhaiThacButton_Click(object sender, RoutedEventArgs e)
        {
            // Implement your functionality here
        }
    }
}
