using MathNet.Numerics;
using SpectrogramProcessing;

namespace SpectrogramTool.Wpf.Models
{
    public class Spectrogram
    {
        public IList<Complex32[]> Complex { get; private set; }
        public float MaxAmplitude { get; private set; }
        public float[,] MagnitudeGrid { get; private set; }
        public float[,] LogMagnitudeGrid { get; private set; }
        public float Length { get; private set; }
        public int SampleRate { get; private set; }

        public Spectrogram(short[] samples, int sampleRate)
        {
            var floatSamples = samples.Normalize();

            Complex = SpectrogramProcessor.CalculateSTFT(floatSamples, 1024, 512);
            LogMagnitudeGrid = SpectrogramProcessor.ProcessToLogMagnitudes(Complex);
            MagnitudeGrid = SpectrogramProcessor.ProcessToMagnitudes(Complex);

            MaxAmplitude = Complex.Max(a => a.Max(v => v.Magnitude));

            Length = (float)samples.Length / (float)sampleRate;

            SampleRate = sampleRate;
        }
    }
}
