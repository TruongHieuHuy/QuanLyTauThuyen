using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using QuanLyTauThuyen.Data;

namespace QuanLyTauThuyen
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ContextTauCaDb? DbContext { get; private set; }
        // Add this property to store the current user's ID
        public static int CurrentUserId { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var optionsBuilder = new DbContextOptionsBuilder<ContextTauCaDb>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-LBM98AQ\\DINHQUY;Database=QuanLyTauThuyen;Trusted_Connection=True;TrustServerCertificate=True;");
            DbContext = new ContextTauCaDb(optionsBuilder.Options);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            DbContext?.Dispose();
            base.OnExit(e);
        }
    }
}