using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BloodDonateManagement.Converters
{
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; }
        public bool UseHidden { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var isTrue = value is bool b && b;
            if (Invert) isTrue = !isTrue;

            if (isTrue)
                return Visibility.Visible;

            return UseHidden ? Visibility.Hidden : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Visibility vis)
            {
                var isVisible = vis == Visibility.Visible;
                return Invert ? !isVisible : isVisible;
            }
            return false;
        }
    }
}
