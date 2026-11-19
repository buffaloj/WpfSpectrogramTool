using SpectrogramProcessing;
using SpectrogramTool.Wpf.Extensions;
using SpectrogramTool.Wpf.Models;
using System.Windows.Media.Imaging;

namespace SpectrogramTool.Wpf.ViewModels
{
    public class SpectrogramViewModel : ViewModelBase
    {
        private BitmapSource _bitmap;
        public BitmapSource Bitmap
        {
            get
            {
                return _bitmap;
            }
            set
            {
                _bitmap = value;
                OnPropertyChanged(nameof(Bitmap));
            }
        }

        public float[,] MagnitudeGrid { get; private set; }

        public int SampleRate { get; private set; }

        public SpectrogramViewModel(Spectrogram spectrogram)
        {
            var bitmap = SpectrogramProcessor.RenderToBitmap(spectrogram.MagnitudeGrid);
            Bitmap = bitmap.ToBitmapSource();

            MagnitudeGrid = spectrogram.MagnitudeGrid;

            SampleRate = spectrogram.SampleRate;
        }
    }
}
