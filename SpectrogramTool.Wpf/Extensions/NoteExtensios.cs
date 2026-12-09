using SpectrogramProcessing;
using SpectrogramTool.Wpf.Models;

namespace SpectrogramTool.Wpf.Extensions
{
    public static class NoteExtensios
    {
        public static EnvelopeSound ToEnvelopeSound(this NoteConfig note, float[,] _magnitudeGrid)
        {
            var envelopes = note.Frequencies.Select(f => new Envelope
            {
                Length = note.Length,
                Amplitudes = _magnitudeGrid.GetRow(f.Index),
                Frequency = f.Freq,
                FundamentalMult = f.FundamentalMult
            }).ToList();

            return new EnvelopeSound
            {
                NoteIndex = (int?)note.NoteIndex,
                Octave = note.Octave,
                Envelopes = envelopes,
            };
        }
    }
}
