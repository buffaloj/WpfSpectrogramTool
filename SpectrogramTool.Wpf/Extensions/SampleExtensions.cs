namespace SpectrogramTool.Wpf.Extensions
{
    internal static class SampleExtensions
    {
        public static short[] To16BitMono(this byte[] samples, int numChannels)
        {
            var monoSamples = samples.ToMono(numChannels);

            short[] finalSamples = new short[monoSamples.Length / 2];
            // Copy byte data block directly into the short array
            Buffer.BlockCopy(monoSamples, 0, finalSamples, 0, monoSamples.Length);

            return finalSamples;
        }

        public static byte[] ToMono(this byte[] samples, int numChannels)
        {
            if (numChannels == 1)
                return samples;

            // A stereo array has 2 channels. Mono will use half the bytes.
            byte[] monoData = new byte[samples.Length / 2];

            // A stereo frame is 4 bytes (2 bytes for Left, 2 bytes for Right).
            for (int i = 0; i < samples.Length; i += 4)
            {
                // 1. Reconstruct 16-bit signed integers for Left and Right
                short left = (short)((samples[i + 1] << 8) | (samples[i] & 0xff));
                short right = (short)((samples[i + 3] << 8) | (samples[i + 2] & 0xff));

                // 2. Average the two channels to create the mono sample
                short monoSample = (short)((left + right) / 2);

                // 3. Convert the mono sample back to 2 bytes and store it
                int targetIndex = i / 2;
                monoData[targetIndex] = (byte)(monoSample & 0xff);       // Low Byte
                monoData[targetIndex + 1] = (byte)((monoSample >> 8) & 0xff); // High Byte
            }

            return monoData;
        }
    }
}
