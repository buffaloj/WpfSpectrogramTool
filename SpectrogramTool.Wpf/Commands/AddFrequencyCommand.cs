using SpectrogramTool.Wpf.ViewModels;
using System.Windows;

namespace SpectrogramTool.Wpf.Commands
{
    public class AddFrequencyCommand : CommandBase
    {
        private readonly EditSoundViewModel _viewModel;

        public AddFrequencyCommand(EditSoundViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Point p)
            {
                _viewModel.AddFrequency(p.Y);
            }
        }
    }
}
