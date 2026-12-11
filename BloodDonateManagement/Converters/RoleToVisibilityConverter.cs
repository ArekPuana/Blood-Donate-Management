using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BloodDonateManagement.Converters
{
    [ValueConversion(typeof(string), typeof(Visibility))]
    public class RoleToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var userRole = value?.ToString() ?? string.Empty;
            var requiredRole = parameter?.ToString() ?? "Admin";

            if (string.Equals(userRole, requiredRole, StringComparison.OrdinalIgnoreCase))
            {
                return Visibility.Visible;
            }

            return Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
