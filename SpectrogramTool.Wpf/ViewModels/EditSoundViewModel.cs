using SoundGeneration;
using SoundSynthesis;
using SpectrogramTool.Wpf.Commands;
using SpectrogramTool.Wpf.Extensions;
using SpectrogramTool.Wpf.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using static SpectrogramTool.Wpf.Models.WesternNotation;

namespace SpectrogramTool.Wpf.ViewModels
{
    public class EditSoundViewModel : ViewModelBase
    {
        private Spectrogram _spectrogram;
        private NoteConfig _currentNote;
        private uint _sourceId;
        private Speaker _speaker;

        //private OnOffSound _sound;
        private OnOffSoundJuggler _sound;

        private SpectrogramViewModel _spectrogramVM;
        public SpectrogramViewModel Spectrogram
        { 
            get
            {
                return _spectrogramVM;
            }
            set
            {
                _spectrogramVM = value;
                OnPropertyChanged(nameof(Spectrogram));
            }
        }

        private Point? _examinationPosition;
        public Point? ExaminePosition
        {
            get
            {
                return _examinationPosition;
            }
            set
            {
                _examinationPosition = value;
                OnPropertyChanged(nameof(ExaminePosition));
                Envelope = GetEnvelope(_spectrogram, _examinationPosition);
            }
        }

        private IList<float>? _envelope;
        public IList<float>? Envelope
        {
            get
            {
                return _envelope;
            }
            set
            {
                _envelope = value;
                OnPropertyChanged(nameof(Envelope));
            }
        }

        private ObservableCollection<float>? _selectedFrequencies;
        public ObservableCollection<float>? SelectedFrequencies
        {
            get
            {
                return _selectedFrequencies;
            }
            set
            {
                _selectedFrequencies = value;
                OnPropertyChanged(nameof(SelectedFrequencies));
            }
        }

        private bool _showFrequencies = true;
        public bool ShowFrequencies
        {
            get
            {
                return _showFrequencies;
            }
            set
            {
                _showFrequencies = value;
                OnPropertyChanged(nameof(ShowFrequencies));
            }
        }

        public ICommand AddFrequencyCommand { get; }
        public ICommand RemoveFrequencyCommand { get; }
        public ICommand PlayWavFileCommand { get; }
        public ICommand PlayFrequenciesCommand { get; }

        public void AddFrequency(double normalizedFreq)
        {
            if (_currentNote == null)
                return;
            
            var row = (int)((1.0 - normalizedFreq) * (_spectrogramVM.MagnitudeGrid.GetLength(1) - 1.0));

            if (!_currentNote.Frequencies.Any(f => f.Index == row))
            {
                var numBuckets = Spectrogram.MagnitudeGrid.GetLength(1);
                var freqStep = Spectrogram.SampleRate / (2 * numBuckets);
                var frequency = row * freqStep;
                int? fundamentalMult = null;

                if (_currentNote.NoteIndex != null)
                    fundamentalMult = WesternNotation.GetFundamentalMult(frequency, _currentNote.NoteIndex.Value, _currentNote.Octave.Value, WesternNotation.Pitch.Stuttgart);

                _currentNote.Frequencies.Add(new Frequency
                {
                    Index = row,
                    Freq = frequency,
                    FundamentalMult = fundamentalMult
                });

                _currentNote.Frequencies = _currentNote.Frequencies.OrderBy(f => f.Index).ToList();

                var list = _currentNote.Frequencies.Select(f => (float)f.Index / (float)numBuckets).ToList();
                SelectedFrequencies = new ObservableCollection<float>(list);
            }

            _sound = MakeSound(_currentNote, _spectrogram, _speaker);
        }

        public void RemoveFrequency(double normalizedFreq)
        {
            if (_currentNote == null)
                return;

            var row = (int)((1.0 - normalizedFreq) * (_spectrogram.MagnitudeGrid.GetLength(1) - 1.0));

            var freq = _currentNote.Frequencies?.FirstOrDefault(f => f.Index == row);
            if (freq != null)
            {
                _currentNote.Frequencies?.Remove(freq);

                var numBuckets = Spectrogram.MagnitudeGrid.GetLength(1);
                var list = _currentNote.Frequencies.Select(f => (float)f.Index / (float)numBuckets).ToList();
                SelectedFrequencies = new ObservableCollection<float>(list);
            }

            _sound = MakeSound(_currentNote, _spectrogram, _speaker);
        }

        public void PlayWavFile()
        {
            _speaker.PlaySamples(_sourceId);
        }

        public void PlayFrequencies()
        {
            _sound.Off();
            _sound.On();
        }

        private static OnOffSoundJuggler MakeSound(NoteConfig note, Spectrogram spectrogram, Speaker speaker)
        {
            var scale = 0.25;
            var envelopeSound = note.ToEnvelopeSound(spectrogram.MagnitudeGrid);
            var func = envelopeSound.ToWaveform(scale);
            //_sound = new OnOffSound(func);
            var sound = new OnOffSoundJuggler(() => new OnOffSound(func));
            sound.onAction = (s) => speaker.PlayStream(s.TryGetSample, s.OnStopped);
            return sound;
        }

        public EditSoundViewModel(Spectrogram spectrogram, NoteConfig note, short[] samples, Speaker speaker)
        {
            _spectrogram = spectrogram;
            _currentNote = note;
            _speaker = speaker;

            _sourceId = speaker.QueueSamples(samples, spectrogram.SampleRate);

            _sound = MakeSound(note, spectrogram, speaker);

            Spectrogram = new SpectrogramViewModel(spectrogram);
            
            var numBuckets = Spectrogram.MagnitudeGrid.GetLength(1);
            var list = _currentNote != null ? _currentNote.Frequencies.Select(f => (float)f.Index / (float)numBuckets).ToList() : new List<float>();
            SelectedFrequencies = new ObservableCollection<float>(list);

            AddFrequencyCommand = new AddFrequencyCommand(this);
            RemoveFrequencyCommand = new RemoveFrequencyCommand(this);
            PlayWavFileCommand = new PlayWavFileCommand(this);
            PlayFrequenciesCommand = new PlayFrequenciesCommand(this);
        }

        public static IList<float>? GetEnvelope(Spectrogram spectrogram, Point? normalizedPos)
        {
            if (normalizedPos == null)
                return null;

            var row = (int)((1.0 - normalizedPos.Value.Y) * (spectrogram.MagnitudeGrid.GetLength(1) - 1.0));

            var envelope = new List<float>(spectrogram.MagnitudeGrid.GetLength(0));
            for (int i = 0; i < spectrogram.MagnitudeGrid.GetLength(0); i++)
            {
                envelope.Add(spectrogram.Complex[i][row].Magnitude / spectrogram.MaxAmplitude);
            }
            return envelope;
        }
    }
}
