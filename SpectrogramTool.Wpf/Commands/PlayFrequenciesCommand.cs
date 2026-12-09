using SpectrogramTool.Wpf.ViewModels;
using System.Windows;

namespace SpectrogramTool.Wpf.Commands
{
    public class PlayFrequenciesCommand : CommandBase
    {
        private readonly EditSoundViewModel _viewModel;

        public PlayFrequenciesCommand(EditSoundViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.PlayFrequencies();
        }
    }
}
