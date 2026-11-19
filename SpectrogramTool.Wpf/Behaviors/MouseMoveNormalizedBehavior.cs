using System.Windows;

namespace SpectrogramTool.Wpf.Behaviors
{
    public class MouseMoveNormalizedBehavior
    {
        public static readonly DependencyProperty NormalizedPositionProperty =
        DependencyProperty.RegisterAttached(
            "NormalizedPosition",
            typeof(Point?),
            typeof(MouseMoveNormalizedBehavior),
            new FrameworkPropertyMetadata(default(Point?)));

        public static Point? GetNormalizedPosition(DependencyObject obj) => (Point?)obj.GetValue(NormalizedPositionProperty);
        public static void SetNormalizedPosition(DependencyObject obj, Point? value) => obj.SetValue(NormalizedPositionProperty, value);

        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsEnabled",
                typeof(bool),
                typeof(MouseMoveNormalizedBehavior),
                new PropertyMetadata(false, OnIsEnabledChanged));

        public static bool GetIsEnabled(DependencyObject obj) => (bool)obj.GetValue(IsEnabledProperty);
        public static void SetIsEnabled(DependencyObject obj, bool value) => obj.SetValue(IsEnabledProperty, value);

        private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element)
            {
                if ((bool)e.NewValue)
                {
                    element.MouseMove += Element_MouseMove;
                    element.MouseEnter += Element_MouseEnter;
                    element.MouseLeave += Element_MouseLeave;
                }
                else
                {
                    element.MouseMove -= Element_MouseMove;
                    element.MouseEnter += Element_MouseEnter;
                    element.MouseLeave += Element_MouseLeave;
                }
            }
        }

        private static void Element_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (sender is FrameworkElement element)
            {
                Point pos = e.GetPosition(element);
                double normX = Math.Clamp(pos.X / element.ActualWidth, 0.0, 1.0);
                double normY = Math.Clamp(pos.Y / element.ActualHeight, 0.0, 1.0);

                SetNormalizedPosition(element, new Point(normX, normY));
            }
        }

        private static void Element_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (sender is FrameworkElement element)
            {
                Point pos = e.GetPosition(element);
                double normX = Math.Clamp(pos.X / element.ActualWidth, 0.0, 1.0);
                double normY = Math.Clamp(pos.Y / element.ActualHeight, 0.0, 1.0);

                SetNormalizedPosition(element, new Point(normX, normY));
            }
        }

        private static void Element_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (sender is FrameworkElement element)
            {
                SetNormalizedPosition(element, null);
            }
        }
    }
}
