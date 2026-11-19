using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace SpectrogramTool.Wpf.Converters
{
    public class EnvelopeConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is IList<float> envelope &&
                values[1] is double width &&
                values[2] is double height)
            {
                var absolutePoints = new PointCollection();
                var count = envelope.Count();
                var step = width / (double)(count-1);
                for (int i = 0; i < count; i++)
                {
                    absolutePoints.Add(new Point(step * i, (1.0-envelope[i]) * height));
                }
                return absolutePoints;
            }
            return null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
