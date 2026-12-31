using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SimRacingSdk.DataManager.Shared.Controls;

// By default, scrolling the wheel over a closed combo box that has focus changes its value, so scrolling a form
// after picking a value silently picks another one. This scrolls the form instead.
public static class ComboBoxWheelGuard
{
    public static void Register()
    {
        EventManager.RegisterClassHandler(
            typeof(ComboBox),
            UIElement.PreviewMouseWheelEvent,
            new MouseWheelEventHandler(OnPreviewMouseWheel));
    }

    private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs args)
    {
        var comboBox = (ComboBox)sender;
        if(comboBox.IsDropDownOpen)
        {
            return;
        }

        args.Handled = true;
        ScrollParent(comboBox, args);
    }

    private static void ScrollParent(ComboBox comboBox, MouseWheelEventArgs args)
    {
        if(VisualTreeHelper.GetParent(comboBox) is not UIElement parent)
        {
            return;
        }

        parent.RaiseEvent(new MouseWheelEventArgs(args.MouseDevice, args.Timestamp, args.Delta)
        {
            RoutedEvent = UIElement.MouseWheelEvent,
            Source = comboBox
        });
    }
}
