using SpectrogramTool.Wpf.ViewModels;
using System.Windows;

namespace SpectrogramTool.Wpf.Commands
{
    public class RemoveFrequencyCommand : CommandBase
    {
        private readonly EditSoundViewModel _viewModel;

        public RemoveFrequencyCommand(EditSoundViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Point p)
            {
                _viewModel.RemoveFrequency(p.Y);
            }
        }
    }
}
