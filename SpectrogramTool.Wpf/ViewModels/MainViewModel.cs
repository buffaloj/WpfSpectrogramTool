using SoundGeneration;
using SpectrogramProcessing;
using SpectrogramTool.Wpf.Commands;
using SpectrogramTool.Wpf.Extensions;
using SpectrogramTool.Wpf.Models;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace SpectrogramTool.Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private AudioStreamer _audioStreamer;
        private Instrument? _instrument;
        private NoteConfig? _currentNote;
        private string? _instrumentConfigPath;
        private string? _wavefilePath;
        private float[,]? _magnitudeGrid;
        private EditSoundViewModel? _currentViewModel;
        public EditSoundViewModel? CurrentViewModel
        {
            get
            {
                return _currentViewModel;
            }
            set
            {
                _currentViewModel = value;
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }
        public ICommand FileDropCommand { get; }
        public ICommand SaveCommand { get; }

        public MainViewModel()
        {
            FileDropCommand = new FileDropCommand(this);
            SaveCommand = new SaveCommand(this);

            var speaker = new Speaker();
            _audioStreamer = new AudioStreamer(speaker);
            _audioStreamer.Start();
        }

        public void Save()
        {
            if (_instrument == null)
                return;

           SaveInstrument();

            if (_currentNote == null || !_currentNote.Frequencies.Any())
                return;

            SaveNote();
        }

        private void SaveInstrument()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string jsonString = JsonSerializer.Serialize(_instrument, options);
            File.WriteAllText(_instrumentConfigPath, jsonString);
        }

        private void SaveNote()
        {
            var envelopes = _currentNote.Frequencies.Select(f => new Envelope
            {
                Length = _currentNote.Length,
                Amplitudes = _magnitudeGrid.GetRow(f.Index),
                Frequency = f.Freq,
                FundamentalMult = f.FundamentalMult
            }).ToList();

            var sound = new EnvelopeSound
            {
                NoteIndex = (int?)_currentNote.NoteIndex,
                Octave = _currentNote.Octave,
                Envelopes = envelopes,
            };

            var root = Path.GetDirectoryName(_wavefilePath);

            var filePath = $"{root}\\{_currentNote.Name}.snd";

            var jsonString = JsonSerializer.Serialize(sound);
            File.WriteAllText(filePath, jsonString);
        }

        public void HandleDrop(DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                if (files.Length > 0)
                {
                    string filePath = files[0];

                    // Verify it is an WAV file
                    string extension = Path.GetExtension(filePath).ToLower();
                    string[] allowedExtensions = { ".wav", ".aiff" };
                    if (Array.Exists(allowedExtensions, ext => ext == extension))
                    {
                        LoadWavFile(filePath);
                    }
                }
            }
        }
        
        private void LoadWavFile(string filePath)
        {
            var wav = LoadWavSamples(filePath);
            var samples = wav.Samples.To16BitMono(wav.Channels);
            var spectrogram = new Spectrogram(samples, wav.SampleRate);
            var name = Path.GetFileNameWithoutExtension(filePath) ?? string.Empty;

            _magnitudeGrid = spectrogram.MagnitudeGrid;
            _instrument = LoadInstrument(filePath);
            _currentNote = _instrument?.Notes.FirstOrDefault(n => n.Name == name);
            _wavefilePath = filePath;

            if (/*_instrument != null && */_currentNote == null)
            {
                _currentNote = new NoteConfig();
                _currentNote.Name = name;

                var index = name.ToWesternNoteIndex();
                if (index != null)
                {
                    _currentNote.NoteIndex = index?.Item1;
                    _currentNote.Octave = index?.Item2;
                }
            }

            _currentNote.Length = (float)samples.Length / (float)wav.SampleRate;

            CurrentViewModel = new EditSoundViewModel(spectrogram, _currentNote, samples, _audioStreamer.Speaker);
        }

        private Instrument? LoadInstrument(string path)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            var root = Path.GetDirectoryName(path);
            var configFilePaths = Directory.GetFiles(root, "*.config");

            foreach (string filePath in configFilePaths)
            {
                var jsonString = File.ReadAllText(filePath);
                _instrumentConfigPath = filePath;
                return JsonSerializer.Deserialize<Instrument>(jsonString) ?? throw new JsonException("Deserialization returned null.");
            }

            return null;
        }

        private WAVSamples LoadWavSamples(string filename)
        {
            var wavPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), filename);
            var wavFile = File.ReadAllBytes(wavPath);

            ValidateWavFile(wavFile, filename);

            // Assuming standard 44-byte WAV header, data starts at index 44
            var samples = new byte[wavFile.Length - 44];
            Array.Copy(wavFile, 44, samples, 0, samples.Length);

            var channels = BitConverter.ToInt16(wavFile, 22);
            var sampleRate = BitConverter.ToInt32(wavFile, 24);
            var bitsPerSample = BitConverter.ToInt16(wavFile, 34);

            return new WAVSamples(
                samples,
                channels,
                sampleRate,
                bitsPerSample);
        }

        private void ValidateWavFile(byte[] bytes, string filename)
        {
            if (bytes.Length <= 44)
                throw new Exception($"{filename} is not a valid WAV file.");

            if (bytes[0] != 'R' || bytes[1] != 'I' || bytes[2] != 'F' || bytes[3] != 'F')
                throw new Exception($"{filename} is not a valid WAV file.");

            if (bytes[8] != 'W' || bytes[9] != 'A' || bytes[10] != 'V' || bytes[11] != 'E')
                throw new Exception($"{filename} is not a valid WAV file.");
        }
    }
}
