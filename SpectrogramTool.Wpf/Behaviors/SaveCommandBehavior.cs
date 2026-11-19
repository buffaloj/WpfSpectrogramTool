using System.Windows;
using System.Windows.Input;

namespace SpectrogramTool.Wpf.Behaviors
{
    public static class SaveCommandBehavior
    {
        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.RegisterAttached(
                "Command",
                typeof(ICommand),
                typeof(SaveCommandBehavior),
                new PropertyMetadata(null, OnCommandChanged));

        public static ICommand GetCommand(DependencyObject obj) =>
            (ICommand)obj.GetValue(CommandProperty);

        public static void SetCommand(DependencyObject obj, ICommand value) =>
            obj.SetValue(CommandProperty, value);

        private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not UIElement element) return;

            // Clean up any existing binding if the command changes
            for (int i = element.CommandBindings.Count - 1; i >= 0; i--)
            {
                if (element.CommandBindings[i].Command == ApplicationCommands.Save)
                {
                    element.CommandBindings.RemoveAt(i);
                }
            }

            // Attach the new CommandBinding
            if (e.NewValue is ICommand)
            {
                var binding = new CommandBinding(
                    ApplicationCommands.Save,
                    OnExecuted,
                    OnCanExecute);

                element.CommandBindings.Add(binding);
            }
        }

        private static void OnCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                var command = GetCommand(d);
                e.CanExecute = command?.CanExecute(e.Parameter) ?? false;
                e.Handled = true;
            }
        }

        private static void OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (sender is DependencyObject d)
            {
                var command = GetCommand(d);
                if (command?.CanExecute(e.Parameter) == true)
                {
                    command.Execute(e.Parameter);
                    e.Handled = true;
                }
            }
        }
    }
}
