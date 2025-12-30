// ---------- ViewModels/AssignmentViewModel.cs - TUZATILDI ----------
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
    public class AssignmentViewModel : BaseViewModel
    {
        private readonly InventoryDbContext _context;

        private ObservableCollection<Employee> _employees;
        private ObservableCollection<Equipment> _availableEquipments;
        private ObservableCollection<Equipment> _assignedEquipments;

        private Employee _selectedEmployee;
        private Equipment _selectedAvailableEquipment;
        private Equipment _selectedAssignedEquipment;
        private Employee _transferToEmployee;

        private int _assignQuantity = 1;
        private string _assignNote;
        private DateTime _assignDate = DateTime.Now;

        public AssignmentViewModel()
        {
            _context = new InventoryDbContext();
            LoadData();
            InitializeCommands();
        }

        #region Properties

        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set => SetProperty(ref _employees, value);
        }

        public ObservableCollection<Equipment> AvailableEquipments
        {
            get => _availableEquipments;
            set => SetProperty(ref _availableEquipments, value);
        }

        public ObservableCollection<Equipment> AssignedEquipments
        {
            get => _assignedEquipments;
            set => SetProperty(ref _assignedEquipments, value);
        }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                if (SetProperty(ref _selectedEmployee, value))
                {
                    LoadAssignedEquipments();
                    OnPropertyChanged(nameof(OtherEmployees));
                }
            }
        }

        public Equipment SelectedAvailableEquipment
        {
            get => _selectedAvailableEquipment;
            set
            {
                if (SetProperty(ref _selectedAvailableEquipment, value) && value != null)
                {
                    OnPropertyChanged(nameof(MaxAssignQuantity));
                    OnPropertyChanged(nameof(CanEditQuantity));
                    AssignQuantity = 1;
                }
            }
        }

        public Equipment SelectedAssignedEquipment
        {
            get => _selectedAssignedEquipment;
            set => SetProperty(ref _selectedAssignedEquipment, value);
        }

        public Employee TransferToEmployee
        {
            get => _transferToEmployee;
            set => SetProperty(ref _transferToEmployee, value);
        }

        public int AssignQuantity
        {
            get => _assignQuantity;
            set => SetProperty(ref _assignQuantity, Math.Max(1, value));
        }

        public string AssignNote
        {
            get => _assignNote;
            set => SetProperty(ref _assignNote, value);
        }

        public DateTime AssignDate
        {
            get => _assignDate;
            set => SetProperty(ref _assignDate, value);
        }

             /// <summary>Maksimal biriktirish miqdori</summary>
        public int MaxAssignQuantity => SelectedAvailableEquipment?.AvailableQuantity ?? 1;

        /// <summary>Miqdor kiritish mumkinmi</summary>
        public bool CanEditQuantity => SelectedAvailableEquipment?.Type == EquipmentType.AdditionalAsset;

        public ObservableCollection<Employee> OtherEmployees =>
            new ObservableCollection<Employee>(
                Employees?.Where(e => e.Id != SelectedEmployee?.Id) ??
                Enumerable.Empty<Employee>());

        #endregion

        #region Commands

        public ICommand AssignCommand { get; private set; }
        public ICommand UnassignCommand { get; private set; }
        public ICommand TransferCommand { get; private set; }
        public ICommand RefreshCommand { get; private set; }

        private void InitializeCommands()
        {
            AssignCommand = new RelayCommand(AssignEquipment, CanAssign);
            UnassignCommand = new RelayCommand(UnassignEquipment, CanUnassign);
            TransferCommand = new RelayCommand(TransferEquipment, CanTransfer);
            RefreshCommand = new RelayCommand(_ => LoadData());
        }

        #endregion

        #region Methods

        private void LoadData()
        {
            try
            {
                var employees = _context.Employees
                    .Where(e => e.IsActive)
                    .OrderBy(e => e.FullName)
                    .ToList();
                Employees = new ObservableCollection<Employee>(employees);

                LoadAvailableEquipments();
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Ma'lumotlarni yuklashda xato: {ex.Message}");
            }
        }

        private void LoadAvailableEquipments()
        {
            try
            {
                var allEquipments = _context.Equipments
                    .Include(e => e.Assignments)
                    .Where(e => e.IsActive)
                    .ToList();

                // Filtrlash: Asosiy vositalar - biriktirilmagan
                //            Qo'shimcha vositalar - qolgan miqdori bor
                var available = allEquipments
                    .Where(e => e.HasAvailableQuantity)
                    .OrderBy(e => e.InventoryNumber)
                    .ToList();

                AvailableEquipments = new ObservableCollection<Equipment>(available);
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Jihozlarni yuklashda xato: {ex.Message}");
            }
        }

        private void LoadAssignedEquipments()
        {
            try
            {
                if (SelectedEmployee == null)
                {
                    AssignedEquipments = new ObservableCollection<Equipment>();
                    return;
                }

                var assigned = _context.Equipments
                    .Include(e => e.Assignments)
                    .Where(e => e.IsActive &&
                           e.Assignments.Any(a => a.EmployeeId == SelectedEmployee.Id))
                    .OrderBy(e => e.InventoryNumber)
                    .ToList();

                // Har bir equipment uchun CurrentAssignment-ni o'rnatish
                foreach (var eq in assigned)
                {
                    eq.CurrentAssignment = eq.Assignments
                        .Where(a => a.EmployeeId == SelectedEmployee.Id)
                        .OrderByDescending(a => a.AssignedDate)
                        .FirstOrDefault();
                }

                AssignedEquipments = new ObservableCollection<Equipment>(assigned);
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Biriktirilgan jihozlarni yuklashda xato: {ex.Message}");
            }
        }

        /// <summary>
        /// JIHOZ BIRIKTIRISH - TUZATILDI
        /// </summary>
        private void AssignEquipment(object parameter)
        {
            try
            {
                if (SelectedEmployee == null || SelectedAvailableEquipment == null)
                    return;

                var equipment = _context.Equipments
                    .Include(e => e.Assignments)
                    .FirstOrDefault(e => e.Id == SelectedAvailableEquipment.Id);

                if (equipment == null) return;

                var employee = SelectedEmployee;
                var quantity = equipment.Type == EquipmentType.AdditionalAsset
                    ? Math.Min(AssignQuantity, equipment.AvailableQuantity)  // Mavjuddan ko'p bo'lmasin
                    : 1;

                if (quantity <= 0)
                {
                    DialogService.ShowWarning("Biriktirish uchun yetarli miqdor yo'q!");
                    return;
                }

                // Yangi Assignment yaratish
                var assignment = new Assignment
                {
                    EquipmentId = equipment.Id,
                    EmployeeId = employee.Id,
                    AssignedDate = AssignDate,
                    AssignedQuantity = quantity,
                    Note = AssignNote
                };
                _context.Assignments.Add(assignment);
                _context.SaveChanges();

                // Asosiy vosita uchun CurrentAssignmentId ni yangilash
                if (equipment.Type == EquipmentType.MainAsset)
                {
                    equipment.CurrentAssignmentId = assignment.Id;
                    _context.SaveChanges();
                }

                // Tarixga yozish
                var history = new AssignmentHistory
                {
                    EquipmentId = equipment.Id,
                    ToEmployeeId = employee.Id,
                    FromEmployeeId = null,
                    ActionDate = AssignDate,
                    Quantity = quantity,
                    Note = AssignNote,
                    ActionType = "Biriktirildi"
                };
                _context.AssignmentHistory.Add(history);
                _context.SaveChanges();

                ClearAssignmentForm();
                LoadAvailableEquipments();
                LoadAssignedEquipments();

                DialogService.ShowMessage(
                    $"'{equipment.Name}' ({quantity} dona) '{employee.FullName}' ga biriktirildi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Biriktrishda xato: {ex.Message}");
            }
        }
        private bool CanAssign(object parameter) =>
            SelectedEmployee != null &&
            SelectedAvailableEquipment != null &&
            AssignQuantity > 0;

        /// <summary>
        /// JIHOZNI OLIB QO'YISH - TUZATILDI
        /// </summary>
        private void UnassignEquipment(object parameter)
        {
            try
            {
                if (SelectedAssignedEquipment == null || SelectedEmployee == null) return;

                var equipment = _context.Equipments
                    .Include(e => e.Assignments)
                    .FirstOrDefault(e => e.Id == SelectedAssignedEquipment.Id);

                if (equipment == null) return;

                // Bu hodimning biriktirmasi
                var assignment = equipment.Assignments
                    .FirstOrDefault(a => a.EmployeeId == SelectedEmployee.Id);

                if (assignment == null)
                {
                    DialogService.ShowWarning("Bu hodimda bunday jihoz yo'q!");
                    return;
                }

                if (!DialogService.Confirm(
                    $"'{equipment.Name}' ({assignment.AssignedQuantity} dona) ni " +
                    $"'{SelectedEmployee.FullName}' dan olib qo'yishni tasdiqlaysizmi?"))
                    return;

                // Tarixga yozish
                var history = new AssignmentHistory
                {
                    EquipmentId = equipment.Id,
                    ToEmployeeId = null,
                    FromEmployeeId = SelectedEmployee.Id,
                    ActionDate = DateTime.Now,
                    Quantity = assignment.AssignedQuantity,
                    Note = AssignNote ?? "Jihoz olib qo'yildi",
                    ActionType = "Olib qo'yildi"
                };
                _context.AssignmentHistory.Add(history);

                // Asosiy vosita uchun CurrentAssignmentId ni tozalash
                if (equipment.Type == EquipmentType.MainAsset)
                {
                    equipment.CurrentAssignmentId = null;
                }

                // Assignment ni o'chirish
                _context.Assignments.Remove(assignment);
                _context.SaveChanges();

                LoadAvailableEquipments();
                LoadAssignedEquipments();

                DialogService.ShowMessage("Jihoz muvaffaqiyatli olib qo'yildi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Olib qo'yishda xato: {ex.Message}");
            }
        }

        private bool CanUnassign(object parameter) =>
            SelectedAssignedEquipment != null;

        /// <summary>
        /// JIHOZNI BOSHQA HODIMGA O'TKAZISH - TUZATILDI
        /// </summary>
        private void TransferEquipment(object parameter)
        {
            try
            {
                if (SelectedAssignedEquipment == null || TransferToEmployee == null)
                    return;

                var equipment = _context.Equipments
                    .Include(e => e.CurrentAssignment)
                    .FirstOrDefault(e => e.Id == SelectedAssignedEquipment.Id);

                if (equipment?.CurrentAssignment == null) return;

                var fromEmployee = SelectedEmployee;
                var toEmployee = TransferToEmployee;

                if (!DialogService.Confirm(
                    $"'{equipment.Name}' jihozini\n" +
                    $"'{fromEmployee.FullName}' dan\n" +
                    $"'{toEmployee.FullName}' ga o'tkazishni tasdiqlaysizmi?"))
                    return;

                var currentAssignment = equipment.CurrentAssignment;

                // 1. Tarixga yozish
                var history = new AssignmentHistory
                {
                    EquipmentId = equipment.Id,
                    FromEmployeeId = fromEmployee.Id,
                    ToEmployeeId = toEmployee.Id,
                    ActionDate = AssignDate,
                    Quantity = currentAssignment.AssignedQuantity,
                    Note = AssignNote ?? $"O'tkazildi: {fromEmployee.FullName} → {toEmployee.FullName}",
                    ActionType = "O'tkazildi"
                };
                _context.AssignmentHistory.Add(history);

                // 2. Assignment ni yangilash
                currentAssignment.EmployeeId = toEmployee.Id;
                currentAssignment.AssignedDate = AssignDate;
                currentAssignment.Note = AssignNote;

                _context.SaveChanges();

                ClearAssignmentForm();
                LoadAssignedEquipments();

                DialogService.ShowMessage(
                    $"'{equipment.Name}' jihoz muvaffaqiyatli o'tkazildi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"O'tkazishda xato: {ex.Message}");
            }
        }

        private bool CanTransfer(object parameter) =>
            SelectedAssignedEquipment != null &&
            TransferToEmployee != null &&
            TransferToEmployee.Id != SelectedEmployee?.Id;

        private void ClearAssignmentForm()
        {
            AssignNote = string.Empty;
            AssignQuantity = 1;
            AssignDate = DateTime.Now;
            TransferToEmployee = null;
            SelectedAvailableEquipment = null;
            SelectedAssignedEquipment = null;
        }

        #endregion
    }
}