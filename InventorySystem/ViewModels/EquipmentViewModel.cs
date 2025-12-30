using System;
using System.Collections.Generic;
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
    /// Jihozlar boshqaruvi uchun ViewModel
    /// Asosiy va Qo'shimcha vositalar
    /// </summary>
    public class EquipmentViewModel : BaseViewModel
    {
        private readonly InventoryDbContext _context;
        private ObservableCollection<Equipment> _equipments;
        private Equipment _selectedEquipment;
        private string _searchText;

        // Yangi jihoz uchun maydonlar
        private string _newInventoryNumber;
        private string _newName;
        private string _newDescription;
        private EquipmentType _newType;
        private int _newQuantity = 1;
        private bool _isEditing;

        public EquipmentViewModel()
        {
            _context = new InventoryDbContext();
            LoadEquipments();
            InitializeCommands();
        }

        #region Properties

        public ObservableCollection<Equipment> Equipments
        {
            get => _equipments;
            set => SetProperty(ref _equipments, value);
        }

        public Equipment SelectedEquipment
        {
            get => _selectedEquipment;
            set
            {
                if (SetProperty(ref _selectedEquipment, value) && value != null)
                {
                    // Tahrirlash uchun yuklash
                    NewInventoryNumber = value.InventoryNumber;
                    NewName = value.Name;
                    NewDescription = value.Description;
                    NewType = value.Type;
                    NewQuantity = value.Quantity;
                }
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
              //  if (SetProperty(ref _searchText, value))
              // SearchEquipments(_searchText);
            }
        }

        public string NewInventoryNumber
        {
            get => _newInventoryNumber;
            set => SetProperty(ref _newInventoryNumber, value);
        }

        public string NewName
        {
            get => _newName;
            set => SetProperty(ref _newName, value);
        }

        public string NewDescription
        {
            get => _newDescription;
            set => SetProperty(ref _newDescription, value);
        }

        public EquipmentType NewType
        {
            get => _newType;
            set
            {
                if (SetProperty(ref _newType, value))
                {
                    // Asosiy vosita uchun miqdor doim 1
                    if (value == EquipmentType.MainAsset)
                        NewQuantity = 1;

                    OnPropertyChanged(nameof(CanEditQuantity));
                }
            }
        }

        public int NewQuantity
        {
            get => _newQuantity;
            set => SetProperty(ref _newQuantity, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public bool CanEditQuantity => NewType == EquipmentType.AdditionalAsset;
        /// <summary>Jihoz turlari ro'yxati (ComboBox uchun)</summary>
        public List<KeyValuePair<EquipmentType, string>> EquipmentTypes { get; } =
            new List<KeyValuePair<EquipmentType, string>>
            {
                new KeyValuePair<EquipmentType, string>(EquipmentType.MainAsset, "Asosiy vosita (unikal raqam)"),
                new KeyValuePair<EquipmentType, string>(EquipmentType.AdditionalAsset, "Qo'shimcha vosita (umumiy raqam)")
            };

        /// <summary>Qo'shimcha vosita tanlanganda miqdor kiritish mumkin</summary>

        #endregion

        #region Commands

        public ICommand AddCommand { get; private set; }
        public ICommand EditCommand { get; private set; }
        public ICommand SaveCommand { get; private set; }
        public ICommand DeleteCommand { get; private set; }
        public ICommand CancelCommand { get; private set; }
        public ICommand RefreshCommand { get; private set; }
        public ICommand GenerateInventoryNumberCommand { get; private set; }
        public ICommand SearchCommand { get; private set; }

      


        private void InitializeCommands()
        {
            AddCommand = new RelayCommand(AddEquipment, CanAddEquipment);
            EditCommand = new RelayCommand(EditEquipment, CanEditEquipment);
            SaveCommand = new RelayCommand(SaveEquipment, CanSaveEquipment);
            DeleteCommand = new RelayCommand(DeleteEquipment, CanDeleteEquipment);
            CancelCommand = new RelayCommand(Cancel);
            RefreshCommand = new RelayCommand(_ => LoadEquipments());
            GenerateInventoryNumberCommand = new RelayCommand(GenerateInventoryNumber);
            SearchCommand = new RelayCommand(SearchEquipments);
        }

        #endregion

        #region Methods

        private void LoadEquipments()
        {
            try
            {
                var list = _context.Equipments
                    .Include(e => e.CurrentAssignment)
                    .Include(e => e.CurrentAssignment.Employee)
                    .Where(e => e.IsActive)
                    .OrderBy(e => e.InventoryNumber)
                    .ToList();
                Equipments = new ObservableCollection<Equipment>(list);
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Jihozlarni yuklashda xato: {ex.Message}");
            }
        }


        private void SearchEquipments(object parameter)
        {
            try
            {
               
                var query = _context.Equipments
                    .Include(e => e.CurrentAssignment)
                    .Include(e => e.CurrentAssignment.Employee)
                    .Where(e => e.IsActive);

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    var search = SearchText.ToLower();
                    query = query.Where(e =>
                        e.InventoryNumber.ToLower().Contains(search) ||
                        e.Name.ToLower().Contains(search) ||
                        e.Description.ToLower().Contains(search));
                }

                Equipments = new ObservableCollection<Equipment>(
                    query.OrderBy(e => e.InventoryNumber).ToList());
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Qidiruvda xato: {ex.Message}");
            }
        }

        /// <summary>Avtomatik inventar raqami yaratish</summary>
        private void GenerateInventoryNumber(object parameter)
        {
            //try
            //{
            //    // Format: AV-YYYY-NNNN (Asosiy vosita) yoki QV-YYYY-NNNN (Qo'shimcha)
            //    var prefix = NewType == EquipmentType.MainAsset ? "AV" : "QV";
            //    var year = DateTime.Now.Year;

            //    // Oxirgi raqamni topish
            //    var lastNumber = _context.Equipments
            //        .Where(e => e.InventoryNumber.StartsWith(prefix + "-" + year))
            //        .OrderByDescending(e => e.InventoryNumber)
            //        .Select(e => e.InventoryNumber)
            //        .FirstOrDefault();

            //    int nextNum = 1;
            //    if (!string.IsNullOrEmpty(lastNumber))
            //    {
            //        var parts = lastNumber.Split('-');
            //        if (parts.Length == 3 && int.TryParse(parts[2], out int lastNum))
            //            nextNum = lastNum + 1;
            //    }

            //    NewInventoryNumber = $"{prefix}-{year}-{nextNum:D4}";
            //}
            //catch (Exception ex)
            //{
            //    DialogService.ShowError($"Raqam yaratishda xato: {ex.Message}");
            //}
        }

        private void AddEquipment(object parameter)
        {
            try
            {
                // Inventar raqami unikal ekanligini tekshirish
                if (_context.Equipments.Any(e =>
                    e.InventoryNumber == NewInventoryNumber && e.IsActive))
                {
                    DialogService.ShowWarning("Bu inventar raqami allaqachon mavjud!");
                    return;
                }

                var equipment = new Equipment
                {
                    InventoryNumber = NewInventoryNumber.Trim(),
                    Name = NewName.Trim(),
                    Description = NewDescription?.Trim(),
                    Type = NewType,
                    Quantity = NewType == EquipmentType.AdditionalAsset ? NewQuantity : 1,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Equipments.Add(equipment);
                _context.SaveChanges();

                ClearForm();
                LoadEquipments();
                DialogService.ShowMessage("Jihoz muvaffaqiyatli qo'shildi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Jihoz qo'shishda xato: {ex.Message}");
            }
        }

        private bool CanAddEquipment(object parameter)
        {
            return !IsEditing &&
                   !string.IsNullOrWhiteSpace(NewInventoryNumber) &&
                   !string.IsNullOrWhiteSpace(NewName) &&
                   (NewType == EquipmentType.MainAsset || NewQuantity > 0);
        }

        private void EditEquipment(object parameter) => IsEditing = true;

        private bool CanEditEquipment(object parameter) =>
            SelectedEquipment != null && !IsEditing;

        private void SaveEquipment(object parameter)
        {
            try
            {
                if (SelectedEquipment == null) return;

                // Inventar raqami o'zgargan bo'lsa, unikal ekanligini tekshirish
                if (SelectedEquipment.InventoryNumber != NewInventoryNumber)
                {
                    if (_context.Equipments.Any(e =>
                        e.InventoryNumber == NewInventoryNumber &&
                        e.Id != SelectedEquipment.Id &&
                        e.IsActive))
                    {
                        DialogService.ShowWarning("Bu inventar raqami allaqachon mavjud!");
                        return;
                    }
                }

                SelectedEquipment.InventoryNumber = NewInventoryNumber.Trim();
                SelectedEquipment.Name = NewName.Trim();
                SelectedEquipment.Description = NewDescription?.Trim();
                SelectedEquipment.Type = NewType;
                SelectedEquipment.Quantity = NewType == EquipmentType.AdditionalAsset
                    ? NewQuantity : 1;

                _context.SaveChanges();

                IsEditing = false;
                LoadEquipments();
                DialogService.ShowMessage("O'zgarishlar saqlandi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"Saqlashda xato: {ex.Message}");
            }
        }

        private bool CanSaveEquipment(object parameter) =>
            IsEditing &&
            !string.IsNullOrWhiteSpace(NewInventoryNumber) &&
            !string.IsNullOrWhiteSpace(NewName);

        private void DeleteEquipment(object parameter)
        {
            try
            {
                if (!DialogService.Confirm(
                    $"'{SelectedEquipment.Name}' jihozini o'chirishni tasdiqlaysizmi?"))
                    return;

                // Biriktirilgan jihozni o'chirib bo'lmaydi
                if (SelectedEquipment.CurrentAssignment != null)
                {
                    DialogService.ShowWarning(
                        "Bu jihoz hodimga biriktirilgan. Avval biriktirmani bekor qiling!");
                    return;
                }

                SelectedEquipment.IsActive = false;
                _context.SaveChanges();

                LoadEquipments();
                ClearForm();
                DialogService.ShowMessage("Jihoz o'chirildi!");
            }
            catch (Exception ex)
            {
                DialogService.ShowError($"O'chirishda xato: {ex.Message}");
            }
        }

        private bool CanDeleteEquipment(object parameter) =>
            SelectedEquipment != null && !IsEditing;

        private void Cancel(object parameter)
        {
            IsEditing = false;
            ClearForm();
        }

        private void ClearForm()
        {
            NewInventoryNumber = string.Empty;
            NewName = string.Empty;
            NewDescription = string.Empty;
            NewType = EquipmentType.MainAsset;
            NewQuantity = 1;
            SelectedEquipment = null;
            IsEditing = false;
        }

        #endregion
    }
}