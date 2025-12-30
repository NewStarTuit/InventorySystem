// ============================================================================
// EmployeeViewModel - Lavozimlar ro'yxati qo'shildi
// ============================================================================

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using InventorySystem.Data;
using InventorySystem.Helpers;
using InventorySystem.Models;

namespace InventorySystem.ViewModels
{
    public class EmployeeViewModel : BaseViewModel
    {
        private readonly InventoryDbContext _context;
        private ObservableCollection<Employee> _employees;
        private Employee _selectedEmployee;
        private string _searchText;
        private string _newFullName;
        private string _newPosition;
        private bool _isEditing;

        public EmployeeViewModel()
        {
            _context = new InventoryDbContext();
            LoadEmployees();
            InitializeCommands();
        }

        #region Properties

        /// <summary>Lavozimlar ro'yxati - ComboBox uchun</summary>
        public List<string> PositionsList { get; } = new List<string>
        {
            "Departament boshlig'i",
            "Bo'lim boshlig'i",
            "Bosh mutaxassis",
            "Yetakchi mutaxassis",
            "1-toifali mutaxassis"
        };

        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set => SetProperty(ref _employees, value);
        }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                if (SetProperty(ref _selectedEmployee, value))
                {
                    if (value != null)
                    {
                        NewFullName = value.FullName;
                        NewPosition = value.Position;
                    }
                }
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    SearchEmployees();
            }
        }

        public string NewFullName
        {
            get => _newFullName;
            set => SetProperty(ref _newFullName, value);
        }

        public string NewPosition
        {
            get => _newPosition;
            set => SetProperty(ref _newPosition, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        #endregion

        #region Commands

        public ICommand AddCommand { get; private set; }
        public ICommand EditCommand { get; private set; }
        public ICommand SaveCommand { get; private set; }
        public ICommand DeleteCommand { get; private set; }
        public ICommand CancelCommand { get; private set; }
        public ICommand RefreshCommand { get; private set; }

        private void InitializeCommands()
        {
            AddCommand = new RelayCommand(AddEmployee, CanAddEmployee);
            EditCommand = new RelayCommand(EditEmployee, CanEditEmployee);
            SaveCommand = new RelayCommand(SaveEmployee, CanSaveEmployee);
            DeleteCommand = new RelayCommand(DeleteEmployee, CanDeleteEmployee);
            CancelCommand = new RelayCommand(Cancel);
            RefreshCommand = new RelayCommand(_ => LoadEmployees());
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

        private void SearchEmployees()
        {
            try
            {
                var query = _context.Employees.Where(e => e.IsActive);

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    var search = SearchText.ToLower();
                    query = query.Where(e =>
                        e.FullName.ToLower().Contains(search) ||
                        e.Position.ToLower().Contains(search));
                }

                Employees = new ObservableCollection<Employee>(
                    query.OrderBy(e => e.FullName).ToList());
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Qidiruvda xato: {ex.Message}");
            }
        }

        private void AddEmployee(object parameter)
        {
            try
            {
                var employee = new Employee
                {
                    FullName = NewFullName.Trim(),
                    Position = NewPosition.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Employees.Add(employee);
                _context.SaveChanges();

                ClearForm();
                LoadEmployees();
                DialogService.ShowMessage("Hodim muvaffaqiyatli qo'shildi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Hodim qo'shishda xato: {ex.Message}");
            }
        }

        private bool CanAddEmployee(object parameter)
        {
            return !IsEditing &&
                   !string.IsNullOrWhiteSpace(NewFullName) &&
                   !string.IsNullOrWhiteSpace(NewPosition);
        }

        private void EditEmployee(object parameter)
        {
            IsEditing = true;
        }

        private bool CanEditEmployee(object parameter) =>
            SelectedEmployee != null && !IsEditing;

        private void SaveEmployee(object parameter)
        {
            try
            {
                if (SelectedEmployee != null)
                {
                    SelectedEmployee.FullName = NewFullName.Trim();
                    SelectedEmployee.Position = NewPosition.Trim();
                    _context.SaveChanges();

                    IsEditing = false;
                    LoadEmployees();
                    DialogService.ShowMessage("O'zgarishlar saqlandi!");
                }
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Saqlashda xato: {ex.Message}");
            }
        }

        private bool CanSaveEmployee(object parameter) =>
            IsEditing &&
            !string.IsNullOrWhiteSpace(NewFullName) &&
            !string.IsNullOrWhiteSpace(NewPosition);

        private void DeleteEmployee(object parameter)
        {
            try
            {
                if (!DialogService.Confirm(
                    $"'{SelectedEmployee.FullName}' hodimini o'chirishni tasdiqlaysizmi?"))
                    return;

                SelectedEmployee.IsActive = false;
                _context.SaveChanges();

                LoadEmployees();
                ClearForm();
                DialogService.ShowMessage("Hodim o'chirildi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"O'chirishda xato: {ex.Message}");
            }
        }

        private bool CanDeleteEmployee(object parameter) =>
            SelectedEmployee != null && !IsEditing;

        private void Cancel(object parameter)
        {
            IsEditing = false;
            ClearForm();
        }

        private void ClearForm()
        {
            NewFullName = string.Empty;
            NewPosition = null;
            SelectedEmployee = null;
            IsEditing = false;
        }

        #endregion
    }
}