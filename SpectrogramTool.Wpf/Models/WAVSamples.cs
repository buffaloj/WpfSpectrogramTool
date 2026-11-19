namespace SpectrogramTool.Wpf.Models
{
    public class WAVSamples
    {
        public WAVSamples(byte[] samples, int channels, int sampleRate, int bitsPerSample)
        {
            Samples = samples;
            Channels = channels;
            SampleRate = sampleRate;
            BitsPerSample = bitsPerSample;
        }

        public byte[] Samples { get; private set; } 
        public int Channels { get; private set; }
        public int SampleRate { get; private set; }
        public int BitsPerSample { get; private set; }
    }
}
