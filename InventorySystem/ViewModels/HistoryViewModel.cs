using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows.Input;
using InventorySystem.Data;
using InventorySystem.Helpers;
using InventorySystem.Models;

namespace InventorySystem.ViewModels
{
    /// <summary>
    /// Tarixni ko'rish va qidirish uchun ViewModel
    /// Inventar raqami yoki hodim bo'yicha qidiruv
    /// </summary>
    public class HistoryViewModel : BaseViewModel
    {
        private readonly InventoryDbContext _context;

        // Qidiruv
        private string _searchInventoryNumber;
        private Employee _selectedEmployee;
        private DateTime? _dateFrom;
        private DateTime? _dateTo;

        // Ro'yxatlar
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<AssignmentHistory> _historyRecords;
        private ObservableCollection<Equipment> _employeeEquipments;

        // Statistika
        private int _totalRecords;
        private string _searchInfo;

        public HistoryViewModel()
        {
            _context = new InventoryDbContext();
            LoadEmployees();
            InitializeCommands();
        }

        #region Properties

        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set => SetProperty(ref _employees, value);
        }

        public ObservableCollection<AssignmentHistory> HistoryRecords
        {
            get => _historyRecords;
            set => SetProperty(ref _historyRecords, value);
        }

        /// <summary>Tanlangan hodimga biriktirilgan (hozirgi va oldingi) jihozlar</summary>
        public ObservableCollection<Equipment> EmployeeEquipments
        {
            get => _employeeEquipments;
            set => SetProperty(ref _employeeEquipments, value);
        }

        public string SearchInventoryNumber
        {
            get => _searchInventoryNumber;
            set => SetProperty(ref _searchInventoryNumber, value);
        }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                if (SetProperty(ref _selectedEmployee, value))
                {
                    // Hodim tanlanganda uning jihozlarini yuklash
                    LoadEmployeeEquipments();
                }
            }
        }

        public DateTime? DateFrom
        {
            get => _dateFrom;
            set => SetProperty(ref _dateFrom, value);
        }

        public DateTime? DateTo
        {
            get => _dateTo;
            set => SetProperty(ref _dateTo, value);
        }

        public int TotalRecords
        {
            get => _totalRecords;
            set => SetProperty(ref _totalRecords, value);
        }

        public string SearchInfo
        {
            get => _searchInfo;
            set => SetProperty(ref _searchInfo, value);
        }

        #endregion

        #region Commands

        public ICommand SearchByInventoryCommand { get; private set; }
        public ICommand SearchByEmployeeCommand { get; private set; }
        public ICommand SearchAllCommand { get; private set; }
        public ICommand ClearSearchCommand { get; private set; }
        public ICommand ExportCommand { get; private set; }

        private void InitializeCommands()
        {
            SearchByInventoryCommand = new RelayCommand(SearchByInventory, CanSearchByInventory);
            SearchByEmployeeCommand = new RelayCommand(SearchByEmployee, CanSearchByEmployee);
            SearchAllCommand = new RelayCommand(SearchAll);
            ClearSearchCommand = new RelayCommand(ClearSearch);
            ExportCommand = new RelayCommand(ExportHistory, CanExport);
        }

        #endregion

        #region Methods

        private void LoadEmployees()
        {
            try
            {
                var list = _context.Employees
                    .Where(e => e.IsActive)
                    .OrderBy(e => e.FullName)
                    .ToList();
                Employees = new ObservableCollection<Employee>(list);
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Hodimlarni yuklashda xato: {ex.Message}");
            }
        }

        /// <summary>
        /// INVENTAR RAQAMI BO'YICHA TARIXNI QIDIRISH
        /// Jihoz qo'lidan qo'lga o'tgan barcha tarix ko'rsatiladi
        /// </summary>
        private void SearchByInventory(object parameter)
        {
            try
            {
                var query = _context.AssignmentHistory
                    .Include(h => h.Equipment)
                    .Include(h => h.FromEmployee)
                    .Include(h => h.ToEmployee)
                    .Where(h => h.Equipment.InventoryNumber.Contains(SearchInventoryNumber));

                // Sana filtri
                if (DateFrom.HasValue)
                    query = query.Where(h => h.ActionDate >= DateFrom.Value);
                if (DateTo.HasValue)
                    query = query.Where(h => h.ActionDate <= DateTo.Value);

                var results = query
                    .OrderByDescending(h => h.ActionDate)
                    .ToList();

                HistoryRecords = new ObservableCollection<AssignmentHistory>(results);
                TotalRecords = results.Count;
                SearchInfo = $"Inventar raqami '{SearchInventoryNumber}' bo'yicha {TotalRecords} ta yozuv topildi";
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Qidiruvda xato: {ex.Message}");
            }
        }

        private bool CanSearchByInventory(object parameter) =>
            !string.IsNullOrWhiteSpace(SearchInventoryNumber);

        /// <summary>
        /// HODIM BO'YICHA TARIXNI QIDIRISH
        /// Hodimga tegishli bo'lgan va undan o'tgan barcha jihozlar
        /// </summary>
        private void SearchByEmployee(object parameter)
        {
            try
            {
                if (SelectedEmployee == null) return;

                var employeeId = SelectedEmployee.Id;
                var query = _context.AssignmentHistory
                    .Include(h => h.Equipment)
                    .Include(h => h.FromEmployee)
                    .Include(h => h.ToEmployee)
                    .Where(h => h.FromEmployeeId == employeeId || h.ToEmployeeId == employeeId);

                if (DateFrom.HasValue)
                    query = query.Where(h => h.ActionDate >= DateFrom.Value);
                if (DateTo.HasValue)
                    query = query.Where(h => h.ActionDate <= DateTo.Value);

                var results = query
                    .OrderByDescending(h => h.ActionDate)
                    .ToList();

                HistoryRecords = new ObservableCollection<AssignmentHistory>(results);
                TotalRecords = results.Count;
                SearchInfo = $"'{SelectedEmployee.FullName}' hodimi bo'yicha {TotalRecords} ta yozuv topildi";
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Qidiruvda xato: {ex.Message}");
            }
        }

        private bool CanSearchByEmployee(object parameter) => SelectedEmployee != null;

        /// <summary>Hodimga biriktirilgan (hozirgi va oldingi) barcha jihozlar</summary>
        private void LoadEmployeeEquipments()
        {
            try
            {
                if (SelectedEmployee == null)
                {
                    EmployeeEquipments = new ObservableCollection<Equipment>();
                    return;
                }

                // Hozir biriktirilgan jihozlar
                var currentEquipments = _context.Equipments
                    .Include(e => e.CurrentAssignment)
                    .Where(e => e.IsActive &&
                                e.CurrentAssignment != null &&
                                e.CurrentAssignment.EmployeeId == SelectedEmployee.Id)
                    .ToList();

                // Oldin biriktirilgan jihozlar (tarixdan)
                var pastEquipmentIds = _context.AssignmentHistory
                    .Where(h => h.ToEmployeeId == SelectedEmployee.Id)
                    .Select(h => h.EquipmentId)
                    .Distinct()
                    .ToList();

                var pastEquipments = _context.Equipments
                    .Where(e => pastEquipmentIds.Contains(e.Id) && e.IsActive)
                    .ToList();

                // Birlashtirilgan ro'yxat (takrorlanmasdan)
                var allEquipments = currentEquipments
                    .Union(pastEquipments)
                    .Distinct()
                    .OrderBy(e => e.InventoryNumber)
                    .ToList();

                EmployeeEquipments = new ObservableCollection<Equipment>(allEquipments);
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Jihozlarni yuklashda xato: {ex.Message}");
            }
        }

        /// <summary>Barcha tarixni ko'rsatish</summary>
        private void SearchAll(object parameter)
        {
            try
            {
                var query = _context.AssignmentHistory
                    .Include(h => h.Equipment)
                    .Include(h => h.FromEmployee)
                    .Include(h => h.ToEmployee)
                    .AsQueryable();

                if (DateFrom.HasValue)
                    query = query.Where(h => h.ActionDate >= DateFrom.Value);
                if (DateTo.HasValue)
                    query = query.Where(h => h.ActionDate <= DateTo.Value);

                var results = query
                    .OrderByDescending(h => h.ActionDate)
                    .Take(500) // Limitlash
                    .ToList();

                HistoryRecords = new ObservableCollection<AssignmentHistory>(results);
                TotalRecords = results.Count;
                SearchInfo = $"Jami {TotalRecords} ta yozuv ko'rsatilmoqda";
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Yuklashda xato: {ex.Message}");
            }
        }

        /// <summary>Qidiruvni tozalash</summary>
        private void ClearSearch(object parameter)
        {
            SearchInventoryNumber = string.Empty;
            SelectedEmployee = null;
            DateFrom = null;
            DateTo = null;
            HistoryRecords = new ObservableCollection<AssignmentHistory>();
            EmployeeEquipments = new ObservableCollection<Equipment>();
            TotalRecords = 0;
            SearchInfo = string.Empty;
        }

        /// <summary>Tarixni CSV ga eksport qilish</summary>
        private void ExportHistory(object parameter)
        {
            try
            {
                if (HistoryRecords == null || !HistoryRecords.Any())
                {
                    DialogService.ShowWarning("Eksport qilish uchun ma'lumot yo'q!");
                    return;
                }

                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"Tarix_{DateTime.Now:yyyyMMdd_HHmmss}",
                    DefaultExt = ".csv",
                    Filter = "CSV files (.csv)|*.csv"
                };

                if (dialog.ShowDialog() == true)
                {
                    var lines = new System.Collections.Generic.List<string>
                    {
                        "Sana;Jihoz;Inventar raqami;Amal;Kimdan;Kimga;Miqdor;Izoh"
                    };

                    foreach (var h in HistoryRecords)
                    {
                        lines.Add(string.Join(";",
                            h.ActionDate.ToString("dd.MM.yyyy HH:mm"),
                            h.Equipment?.Name ?? "",
                            h.Equipment?.InventoryNumber ?? "",
                            h.ActionType,
                            h.FromEmployee?.FullName ?? "Ombor",
                            h.ToEmployee?.FullName ?? "Ombor",
                            h.Quantity,
                            h.Note ?? ""
                        ));
                    }

                    System.IO.File.WriteAllLines(dialog.FileName, lines,
                        System.Text.Encoding.UTF8);
                    DialogService.ShowMessage($"Fayl saqlandi: {dialog.FileName}");
                }
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Eksportda xato: {ex.Message}");
            }
        }

        private bool CanExport(object parameter) =>
            HistoryRecords != null && HistoryRecords.Any();

        #endregion
    }
}