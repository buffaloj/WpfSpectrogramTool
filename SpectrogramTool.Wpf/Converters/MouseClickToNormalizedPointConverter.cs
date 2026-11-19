using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace SpectrogramTool.Wpf.Converters
{
    public class MouseClickToNormalizedPointConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var args = value as MouseButtonEventArgs;
            var element = parameter as FrameworkElement;

            if (args == null || element == null)
                return DependencyProperty.UnsetValue;

            Point absolutePoint = args.GetPosition(element);

            double normalizedX = absolutePoint.X / element.ActualWidth;
            double normalizedY = absolutePoint.Y / element.ActualHeight;

            return new Point(normalizedX, normalizedY);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
