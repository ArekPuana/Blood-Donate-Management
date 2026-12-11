using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BloodDonateManagement.Converters
{
    [ValueConversion(typeof(string), typeof(Brush))]
    public class StatusToBrushConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var status = value?.ToString()?.Trim() ?? string.Empty;
            var param = parameter?.ToString()?.Trim();

            if (param == "Background")
            {
                return status switch
                {
                    // Active / Success states (Fresh Mint Green)
                    "Đang diễn ra" or "Đủ điều kiện" or "Đã hiến" or "Đang lưu trữ" or "Hoạt động" =>
                        new SolidColorBrush(Color.FromRgb(220, 252, 231)), // #DCFCE7

                    // Upcoming / Info states (Bright Sky Blue)
                    "Sắp diễn ra" or "Đã đăng ký" or "Đã khám" =>
                        new SolidColorBrush(Color.FromRgb(219, 234, 254)), // #DBEAFE

                    // Warning / Pending (Warm Amber)
                    "Sắp hết hạn" or "Cần dùng sớm" =>
                        new SolidColorBrush(Color.FromRgb(254, 243, 199)), // #FEF3C7

                    // Used states (Royal Lilac)
                    "Đã sử dụng" =>
                        new SolidColorBrush(Color.FromRgb(243, 232, 255)), // #F3E8FF

                    // Danger / Ineligible / Expired / Blocked states (Crisp Rose Red)
                    "Không đủ điều kiện" or "Đã hủy" or "Hết hạn" or "Đã khóa" =>
                        new SolidColorBrush(Color.FromRgb(254, 226, 226)), // #FEE2E2

                    // Ended state (Clean Slate Tint)
                    "Đã kết thúc" =>
                        new SolidColorBrush(Color.FromRgb(241, 245, 249)), // #F1F5F9

                    _ => new SolidColorBrush(Color.FromRgb(241, 245, 249))
                };
            }

            if (param == "Border")
            {
                return status switch
                {
                    "Đang diễn ra" or "Đủ điều kiện" or "Đã hiến" or "Đang lưu trữ" or "Hoạt động" =>
                        new SolidColorBrush(Color.FromRgb(134, 239, 172)), // #86EFAC

                    "Sắp diễn ra" or "Đã đăng ký" or "Đã khám" =>
                        new SolidColorBrush(Color.FromRgb(147, 197, 253)), // #93C5FD

                    "Sắp hết hạn" or "Cần dùng sớm" =>
                        new SolidColorBrush(Color.FromRgb(253, 230, 138)), // #FDE68A

                    "Đã sử dụng" =>
                        new SolidColorBrush(Color.FromRgb(216, 180, 254)), // #D8B4FE

                    "Không đủ điều kiện" or "Đã hủy" or "Hết hạn" or "Đã khóa" =>
                        new SolidColorBrush(Color.FromRgb(252, 165, 165)), // #FCA5A5

                    "Đã kết thúc" =>
                        new SolidColorBrush(Color.FromRgb(203, 213, 225)), // #CBD5E1

                    _ => new SolidColorBrush(Color.FromRgb(203, 213, 225))
                };
            }

            // Foreground (High-Contrast, Sharp, Bold colors for maximum legibility)
            return status switch
            {
                // Dark Forest Green (High contrast on #DCFCE7)
                "Đang diễn ra" or "Đủ điều kiện" or "Đã hiến" or "Đang lưu trữ" or "Hoạt động" =>
                    new SolidColorBrush(Color.FromRgb(21, 128, 61)), // #15803D

                // Deep Royal Blue (High contrast on #DBEAFE)
                "Sắp diễn ra" or "Đã đăng ký" or "Đã khám" =>
                    new SolidColorBrush(Color.FromRgb(29, 78, 216)), // #1D4ED8

                // Deep Warm Amber (High contrast on #FEF3C7)
                "Sắp hết hạn" or "Cần dùng sớm" =>
                    new SolidColorBrush(Color.FromRgb(180, 83, 9)), // #B45309

                // Deep Rich Purple (High contrast on #F3E8FF)
                "Đã sử dụng" =>
                    new SolidColorBrush(Color.FromRgb(109, 40, 217)), // #6D28D9

                // Deep Bold Crimson (High contrast on #FEE2E2)
                "Không đủ điều kiện" or "Đã hủy" or "Hết hạn" or "Đã khóa" =>
                    new SolidColorBrush(Color.FromRgb(185, 28, 28)), // #B91C1C

                // Deep Slate Charcoal (High contrast on #F1F5F9)
                "Đã kết thúc" =>
                    new SolidColorBrush(Color.FromRgb(51, 65, 85)), // #334155

                _ => new SolidColorBrush(Color.FromRgb(30, 41, 59)) // #1E293B
            };
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
