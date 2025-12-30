using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace InventorySystem.Helpers
{
    /// <summary>
    /// Foydali kengaytma metodlar
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// ObservableCollection ga to'plam qo'shish
        /// </summary>
        public static void AddRange<T>(this ObservableCollection<T> collection,
            System.Collections.Generic.IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                collection.Add(item);
            }
        }

        /// <summary>
        /// String ni xavfsiz trim qilish
        /// </summary>
        public static string SafeTrim(this string value)
        {
            return value?.Trim() ?? string.Empty;
        }

        /// <summary>
        /// Sanani o'zbek formatida ko'rsatish
        /// </summary>
        public static string ToUzbekFormat(this DateTime date)
        {
            return date.ToString("dd.MM.yyyy HH:mm");
        }

        /// <summary>
        /// Qisqartirilgan sana
        /// </summary>
        public static string ToShortUzbekFormat(this DateTime date)
        {
            return date.ToString("dd.MM.yyyy");
        }
    }
}