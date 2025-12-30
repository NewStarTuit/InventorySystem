using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace InventorySystem.ViewModels
{
    /// <summary>
    /// Barcha ViewModellar uchun asosiy klass
    /// INotifyPropertyChanged implementatsiyasi
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Property o'zgarganda UI ni xabardor qilish</summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>Property qiymatini o'zgartirish va xabardor qilish</summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
