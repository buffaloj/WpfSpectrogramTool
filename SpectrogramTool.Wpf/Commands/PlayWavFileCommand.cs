using SpectrogramTool.Wpf.ViewModels;

namespace SpectrogramTool.Wpf.Commands
{
    public class PlayWavFileCommand : CommandBase
    {
        private readonly EditSoundViewModel _viewModel;

        public PlayWavFileCommand(EditSoundViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.PlayWavFile();
        }
    }
}
