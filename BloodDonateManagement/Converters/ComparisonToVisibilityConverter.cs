using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BloodDonateManagement.Converters
{
    [ValueConversion(typeof(object), typeof(Visibility))]
    public class ComparisonToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null || parameter == null) 
                return Invert ? Visibility.Visible : Visibility.Collapsed;

            var match = string.Equals(value.ToString(), parameter.ToString(), StringComparison.OrdinalIgnoreCase);
            if (Invert) match = !match;

            return match ? Visibility.Visible : Visibility.Collapsed;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
