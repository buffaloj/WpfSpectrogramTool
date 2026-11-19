using SpectrogramTool.Wpf.ViewModels;

namespace SpectrogramTool.Wpf.Commands
{
    public class SaveCommand : CommandBase
    {
        private MainViewModel _mainViewModel;

        public SaveCommand(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
        }

        public override bool CanExecute(object? parameter)
        {
            return _mainViewModel.CurrentViewModel != null;
        }

        public override void Execute(object? parameter)
        {
            _mainViewModel?.Save();
        }
    }
}
