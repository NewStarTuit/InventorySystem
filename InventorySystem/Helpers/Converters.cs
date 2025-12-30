using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using InventorySystem.Models;

namespace InventorySystem.Helpers
{
    /// <summary>
    /// Bool qiymatni teskari aylantirish
    /// IsEditing=true bo'lsa, false qaytaradi
    /// </summary>
    public class InverseBoolConverter : IValueConverter
    {
        // Singleton instance - XAML da to'g'ridan-to'g'ri ishlatish uchun
        public static readonly InverseBoolConverter Instance = new InverseBoolConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
                return !boolValue;
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
                return !boolValue;
            return value;
        }
    }

    /// <summary>
    /// Bool qiymatni Visibility ga teskari aylantirish
    /// true = Collapsed, false = Visible
    /// </summary>
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue && boolValue)
                return Visibility.Collapsed;
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Null qiymatni Visibility ga aylantirish
    /// null = Collapsed, not null = Visible
    /// </summary>
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// EquipmentType enum ni o'zbekcha matnga aylantirish
    /// </summary>
    public class EquipmentTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is EquipmentType type)
            {
                return type == EquipmentType.MainAsset
                    ? "Asosiy vosita"
                    : "Qo'shimcha vosita";
            }
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str)
            {
                return str.Contains("Asosiy")
                    ? EquipmentType.MainAsset
                    : EquipmentType.AdditionalAsset;
            }
            return EquipmentType.MainAsset;
        }
    }

    /// <summary>
    /// Assignment holatini tekstga aylantirish
    /// </summary>
    public class AssignmentStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Assignment assignment && assignment != null)
            {
                return "✅ Biriktirilgan";
            }
            return "📦 Biriktirilmagan";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Sanani formatlash uchun
    /// </summary>
    public class DateFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime date)
            {
                string format = parameter as string ?? "dd.MM.yyyy HH:mm";
                return date.ToString(format);
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Tarix amal turini rangga aylantirish (agar kerak bo'lsa)
    /// </summary>
    public class ActionTypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string actionType)
            {
                switch (actionType)
                {
                    case "Biriktirildi":
                        return "#4CAF50"; // Yashil
                    case "O'tkazildi":
                        return "#FF9800"; // Sariq
                    case "Olib qo'yildi":
                        return "#F44336"; // Qizil
                    default:
                        return "#757575"; // Kulrang
                }
            }
            return "#757575";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }


}