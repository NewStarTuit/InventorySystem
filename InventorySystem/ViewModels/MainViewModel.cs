using System.Windows.Input;
using InventorySystem.Helpers;

namespace InventorySystem.ViewModels
{
    /// <summary>
    /// Asosiy oyna uchun ViewModel
    /// Navigatsiya va umumiy boshqaruv
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentViewModel;
        private string _currentViewTitle;

        // Child ViewModellar
        private EmployeeViewModel _employeeViewModel;
        private EquipmentViewModel _equipmentViewModel;
        private AssignmentViewModel _assignmentViewModel;
        private HistoryViewModel _historyViewModel;

        public MainViewModel()
        {
            InitializeCommands();
            // Boshlang'ich ko'rinish
            ShowEmployees(null);
        }

        #region Properties

        /// <summary>Hozirgi ko'rsatilayotgan ViewModel</summary>
        public BaseViewModel CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        /// <summary>Joriy sahifa sarlavhasi</summary>
        public string CurrentViewTitle
        {
            get => _currentViewTitle;
            set => SetProperty(ref _currentViewTitle, value);
        }

        #endregion

        #region Commands

        public ICommand ShowEmployeesCommand { get; private set; }
        public ICommand ShowEquipmentsCommand { get; private set; }
        public ICommand ShowAssignmentCommand { get; private set; }
        public ICommand ShowHistoryCommand { get; private set; }

        private void InitializeCommands()
        {
            ShowEmployeesCommand = new RelayCommand(ShowEmployees);
            ShowEquipmentsCommand = new RelayCommand(ShowEquipments);
            ShowAssignmentCommand = new RelayCommand(ShowAssignment);
            ShowHistoryCommand = new RelayCommand(ShowHistory);
        }

        #endregion

        #region Navigation Methods

        private void ShowEmployees(object parameter)
        {
            _employeeViewModel = _employeeViewModel ?? new EmployeeViewModel();
            CurrentViewModel = _employeeViewModel;
            CurrentViewTitle = "👥 Hodimlar boshqaruvi";
        }

        private void ShowEquipments(object parameter)
        {
            _equipmentViewModel = _equipmentViewModel ?? new EquipmentViewModel();
            CurrentViewModel = _equipmentViewModel;
            CurrentViewTitle = "🖥️ Jihozlar boshqaruvi";
        }

        private void ShowAssignment(object parameter)
        {
            _assignmentViewModel = new AssignmentViewModel(); // Har safar yangi
            CurrentViewModel = _assignmentViewModel;
            CurrentViewTitle = "🔗 Jihoz biriktirish";
        }

        private void ShowHistory(object parameter)
        {
            _historyViewModel = new HistoryViewModel();
            CurrentViewModel = _historyViewModel;
            CurrentViewTitle = "📋 Tarixni ko'rish";
        }

        #endregion
    }
}