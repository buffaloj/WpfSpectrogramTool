using System.Windows.Media;
using System.Globalization;
using System.Windows.Data;

namespace SpectrogramTool.Wpf.Converters
{
    public class EnvelopeBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // If the property is null, return Red; otherwise, return White
            if (value == null)
            {
                return Brushes.Red;
            }
            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
