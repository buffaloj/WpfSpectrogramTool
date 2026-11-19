using System.Windows;
using System.Windows.Input;

namespace SpectrogramTool.Wpf.Behaviors
{
    public static class NormalizedRightClickBehavior
    {
        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.RegisterAttached(
                "Command",
                typeof(ICommand),
                typeof(NormalizedRightClickBehavior),
                new PropertyMetadata(null, OnCommandChanged));

        public static ICommand GetCommand(DependencyObject obj) => (ICommand)obj.GetValue(CommandProperty);
        public static void SetCommand(DependencyObject obj, ICommand value) => obj.SetValue(CommandProperty, value);

        private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                // Detach old handler to prevent memory leaks
                element.MouseRightButtonDown -= OnMouseRightButtonDown;

                if (e.NewValue != null)
                {
                    element.MouseRightButtonDown += OnMouseRightButtonDown;
                }
            }
        }

        private static void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element)
            {
                ICommand command = GetCommand(element);
                if (command == null) return;

                // Ensure valid dimensions to avoid division by zero
                if (element.ActualWidth <= 0 || element.ActualHeight <= 0) return;

                // Get position relative to the clicked element
                Point rawPoint = e.GetPosition(element);

                // Normalize between 0.0 and 1.0
                double normalizedX = rawPoint.X / element.ActualWidth;
                double normalizedY = rawPoint.Y / element.ActualHeight;
                Point normalizedPoint = new Point(normalizedX, normalizedY);

                if (command.CanExecute(normalizedPoint))
                {
                    command.Execute(normalizedPoint);
                }
            }
        }
    }
}
