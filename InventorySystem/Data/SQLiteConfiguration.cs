using InventorySystem.Models;
using System;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.Core.Common;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.SQLite;
using System.Data.SQLite.EF6;
using System.IO;

namespace InventorySystem.Data
{
    /// <summary>
    /// SQLite uchun Entity Framework konfiguratsiyasi
    /// App.xaml.cs da chaqirilishi kerak
    /// </summary>
    public class SQLiteConfiguration : DbConfiguration
    {
        public SQLiteConfiguration()
        {
            SetProviderFactory("System.Data.SQLite", SQLiteFactory.Instance);

            // TO'G'RI namespace - System.Data.Entity.Core.Common
            var providerServices = (System.Data.Entity.Core.Common.DbProviderServices)
                SQLiteProviderFactory.Instance.GetService(
                    typeof(System.Data.Entity.Core.Common.DbProviderServices));

            SetProviderServices("System.Data.SQLite", providerServices);
        }
    }

}
