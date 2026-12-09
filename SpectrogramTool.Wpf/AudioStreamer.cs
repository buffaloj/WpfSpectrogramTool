using SoundGeneration;
using System.Diagnostics;
using System.Windows.Threading;

namespace SpectrogramTool.Wpf
{
    public class AudioStreamer
    {
        private Task? _audioTask;
        private CancellationTokenSource? _cts;

        public AudioStreamer(Speaker speaker)
        {
            Speaker = speaker;
        }

        public Speaker Speaker { get; private set; }

        public void Start()
        {
            if (_audioTask != null && !_audioTask.IsCompleted) return;

            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            // TaskCreationOptions.LongRunning spins up a dedicated background OS thread
            _audioTask = Task.Factory.StartNew(
                () =>
                {
                    while (!token.IsCancellationRequested)
                    {
                        try
                        {
                           // Dispatcher.BeginInvoke(new Action(() =>
                           // {
                                Speaker.Update();
                           // }));

                            // Prevent 100% CPU usage while testing
                            Thread.Sleep(20);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine(ex.Message);
                        }
                    }
                },
                token,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default);
        }
    }
}
