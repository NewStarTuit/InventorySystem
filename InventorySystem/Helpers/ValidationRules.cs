using System.Globalization;
using System.Windows.Controls;

namespace InventorySystem.Helpers
{
    /// <summary>
    /// Matn bo'sh emasligini tekshirish
    /// </summary>
    public class NotEmptyValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (string.IsNullOrWhiteSpace(value?.ToString()))
            {
                return new ValidationResult(false, "Bu maydon to'ldirilishi shart!");
            }
            return ValidationResult.ValidResult;
        }
    }

    /// <summary>
    /// Musbat son ekanligini tekshirish
    /// </summary>
    public class PositiveNumberValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (!int.TryParse(value?.ToString(), out int number) || number <= 0)
            {
                return new ValidationResult(false, "Musbat son kiriting!");
            }
            return ValidationResult.ValidResult;
        }
    }

    /// <summary>
    /// Inventar raqami formatini tekshirish
    /// </summary>
    public class InventoryNumberValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string text = value?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(text))
            {
                return new ValidationResult(false, "Inventar raqami kiritilishi shart!");
            }

            if (text.Length < 3)
            {
                return new ValidationResult(false, "Inventar raqami kamida 3 ta belgidan iborat bo'lishi kerak!");
            }

            return ValidationResult.ValidResult;
        }
    }
}
