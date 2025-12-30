using InventorySystem.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace InventorySystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Ma'lumotlar bazasini yaratish
                InventoryDbContext.InitializeDatabase();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    $"Ma'lumotlar bazasini yaratishda xato:\n{ex.Message}",
                    "Xato",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
        }
    }
}
