using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SpectrogramTool.Wpf.Converters
{
    public class NullToVisibilityConverter : IValueConverter
    {
        // Set to true if you want null -> Visible and non-null -> Collapsed
        public bool Invert { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isNull = value == null;
            if (Invert)
            {
                isNull = !isNull;
            }

            return isNull ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
