using System.Windows;

namespace InventorySystem.Helpers
{
    /// <summary>
    /// Dialog oynalarini ko'rsatish uchun servis
    /// ViewModel dan UI bilan aloqa qilish
    /// </summary>
    public static class DialogService
    {
        /// <summary>Xabar ko'rsatish</summary>
        public static void ShowMessage(string message, string title = "Ma'lumot")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>Xato ko'rsatish</summary>
        public static void ShowError(string message, string title = "Xato")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>Tasdiqlash so'rash</summary>
        public static bool Confirm(string message, string title = "Tasdiqlash")
        {
            return MessageBox.Show(message, title, MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        /// <summary>Ogohlantirish</summary>
        public static void ShowWarning(string message, string title = "Ogohlantirish")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}