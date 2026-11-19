using SpectrogramTool.Wpf.ViewModels;
using System.Windows;

namespace SpectrogramTool.Wpf.Commands
{
    public class FileDropCommand : CommandBase
    {
        private MainViewModel _mainViewModel;

        public FileDropCommand(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is DragEventArgs e)
            {
                _mainViewModel.HandleDrop(e);
            }
        }
    }
}
