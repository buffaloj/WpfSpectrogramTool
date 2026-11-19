using SpectrogramTool.Wpf.Data;
using System.Globalization;
using System.Windows.Data;

namespace SpectrogramTool.Wpf.Converters
{
    public class SelectedFrequencyConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is IList<float> frequencies &&
            //if (values[0] is IList<Frequency> frequencies &&
                values[1] is double width &&
                values[2] is double height)
            {
                var noteLines = new List<LineModel>();
                var count = frequencies.Count();
                var step = width / (double)(count-1);
                foreach (var freq in frequencies)
                {
                    //var y = (1.0 - (freq.Index / 512.0)) * height;
                    var y = (1.0 - freq) * height;
                    noteLines.Add(new LineModel
                    {
                        X1 = 0,
                        Y1 = y,
                        X2 = width-1,
                        Y2 = y
                    });
                }
                return noteLines;
            }
            return null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
