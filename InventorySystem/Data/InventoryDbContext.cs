using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.SQLite;
using System.IO;
using System.Runtime.Remoting.Contexts;
using InventorySystem.Models;

namespace InventorySystem.Data
{
    /// <summary>
    /// SQLite bilan ishlovchi DbContext
    /// Entity Framework Code First yondashuvi
    /// </summary>
    [DbConfigurationType(typeof(SQLiteConfiguration))]
    public class InventoryDbContext : DbContext
    {
        // Connection string to'g'ridan-to'g'ri beriladi
        public InventoryDbContext()
            : base(CreateConnection(), true)
        {
            // Initializer o'chirilgan - qo'lda yaratamiz
            Database.SetInitializer<InventoryDbContext>(null);
        }

        private static DbConnection CreateConnection()
        {
            // DB fayl yo'li
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Inventory.db");

            // Connection yaratish
            var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;BinaryGUID=False;");

            return connection;
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<AssignmentHistory> AssignmentHistory { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Equipment -> Assignments (One-to-Many) - Qo'shimcha vositalar uchun
            modelBuilder.Entity<Equipment>()
                .HasMany(e => e.Assignments)
                .WithRequired(a => a.Equipment)
                .HasForeignKey(a => a.EquipmentId)
                .WillCascadeOnDelete(false);

            // Equipment -> CurrentAssignment (Optional, faqat Asosiy vositalar uchun)
            modelBuilder.Entity<Equipment>()
                .HasOptional(e => e.CurrentAssignment)
                .WithMany()
                .HasForeignKey(e => e.CurrentAssignmentId)
                .WillCascadeOnDelete(false);

            // Employee -> Assignments
            modelBuilder.Entity<Assignment>()
                .HasRequired(a => a.Employee)
                .WithMany(e => e.Assignments)
                .HasForeignKey(a => a.EmployeeId)
                .WillCascadeOnDelete(false);

            // History relationships...
            modelBuilder.Entity<AssignmentHistory>()
                .HasRequired(h => h.Equipment)
                .WithMany(e => e.History)
                .HasForeignKey(h => h.EquipmentId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AssignmentHistory>()
                .HasOptional(h => h.ToEmployee)
                .WithMany()
                .HasForeignKey(h => h.ToEmployeeId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AssignmentHistory>()
                .HasOptional(h => h.FromEmployee)
                .WithMany()
                .HasForeignKey(h => h.FromEmployeeId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }

        /// <summary>
        /// Ma'lumotlar bazasi va jadvallarni yaratish
        /// App.xaml.cs dan chaqiriladi
        /// </summary>
        public static void InitializeDatabase()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Inventory.db");

            // Agar DB mavjud bo'lmasa yoki bo'sh bo'lsa - yaratish
            bool needsCreation = !File.Exists(dbPath) || new FileInfo(dbPath).Length == 0;

            if (needsCreation)
            {
                // Bo'sh fayl bo'lsa o'chirish
                if (File.Exists(dbPath))
                    File.Delete(dbPath);

                // Yangi DB fayl yaratish
                SQLiteConnection.CreateFile(dbPath);
            }

            // Jadvallarni yaratish
            using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                connection.Open();

                string createTables = @"
                    -- Hodimlar jadvali
                    CREATE TABLE IF NOT EXISTS Employees (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Position TEXT NOT NULL,
                        IsActive INTEGER DEFAULT 1,
                        CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                    );

                    -- Jihozlar jadvali
                    CREATE TABLE IF NOT EXISTS Equipments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        InventoryNumber TEXT NOT NULL UNIQUE,
                        Name TEXT NOT NULL,
                        Description TEXT,
                        Type INTEGER DEFAULT 0,
                        Quantity INTEGER DEFAULT 1,
                        IsActive INTEGER DEFAULT 1,
                        CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                        CurrentAssignmentId INTEGER NULL,
                        FOREIGN KEY (CurrentAssignmentId) REFERENCES Assignments(Id)
                    );

                    -- Biriktirmalar jadvali
                    CREATE TABLE IF NOT EXISTS Assignments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EquipmentId INTEGER NOT NULL,
                        EmployeeId INTEGER NOT NULL,
                        AssignedDate TEXT DEFAULT CURRENT_TIMESTAMP,
                        AssignedQuantity INTEGER DEFAULT 1,
                        Note TEXT,
                        FOREIGN KEY (EquipmentId) REFERENCES Equipments(Id),
                        FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
                    );

                    -- Tarix jadvali
                    CREATE TABLE IF NOT EXISTS AssignmentHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EquipmentId INTEGER NOT NULL,
                        ToEmployeeId INTEGER,
                        FromEmployeeId INTEGER,
                        ActionDate TEXT DEFAULT CURRENT_TIMESTAMP,
                        Quantity INTEGER DEFAULT 1,
                        Note TEXT,
                        ActionType TEXT,
                        FOREIGN KEY (EquipmentId) REFERENCES Equipments(Id),
                        FOREIGN KEY (ToEmployeeId) REFERENCES Employees(Id),
                        FOREIGN KEY (FromEmployeeId) REFERENCES Employees(Id)
                    );

                    -- Indekslar
                    CREATE INDEX IF NOT EXISTS idx_equipment_inventory ON Equipments(InventoryNumber);
                    CREATE INDEX IF NOT EXISTS idx_history_equipment ON AssignmentHistory(EquipmentId);
                    CREATE INDEX IF NOT EXISTS idx_history_date ON AssignmentHistory(ActionDate);
                ";

                using (var command = new SQLiteCommand(createTables, connection))
                {
                    command.ExecuteNonQuery();
                }

                connection.Close();
            }
        }
    }
}