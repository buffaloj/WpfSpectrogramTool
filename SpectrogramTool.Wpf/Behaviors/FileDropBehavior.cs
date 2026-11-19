using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Input;

namespace SpectrogramTool.Wpf.Behaviors
{
    public class FileDropBehavior : Behavior<UIElement>
    {
        public static readonly DependencyProperty DropCommandProperty =
        DependencyProperty.Register("DropCommand", typeof(ICommand), typeof(FileDropBehavior), new PropertyMetadata(null));

        public ICommand DropCommand
        {
            get => (ICommand)GetValue(DropCommandProperty);
            set => SetValue(DropCommandProperty, value);
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.AllowDrop = true;
            AssociatedObject.Drop += OnDrop;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Drop -= OnDrop;
            base.OnDetaching();
        }

        private void OnDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                if (e.Data.GetData(DataFormats.FileDrop) is string[] files && DropCommand?.CanExecute(files) == true)
                {
                    DropCommand.Execute(files);
                }
            }
        }
    }
}
